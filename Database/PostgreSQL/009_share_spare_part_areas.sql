BEGIN;
SET LOCAL lock_timeout = '8s';

DO $migration$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name = 'sparepart_Area' AND column_name = 'StorageId'
    ) THEN
        RETURN;
    END IF;

    LOCK TABLE public."sparepart_Area", public."sparepart_AreaStock",
        public."sparepart_Transaction" IN ACCESS EXCLUSIVE MODE;

    ALTER TABLE public."sparepart_AreaStock" ADD COLUMN "StorageId" integer;
    UPDATE public."sparepart_AreaStock" s SET "StorageId" = a."StorageId"
    FROM public."sparepart_Area" a WHERE a."Id" = s."AreaId";
    ALTER TABLE public."sparepart_AreaStock"
        ALTER COLUMN "StorageId" SET NOT NULL,
        ADD CONSTRAINT "fk_sparepart_AreaStock_storage" FOREIGN KEY ("StorageId") REFERENCES public."sparepart_Storage" ("Id"),
        DROP CONSTRAINT "sparepart_AreaStock_pkey",
        ADD PRIMARY KEY ("MaterialId", "AreaId", "StorageId");

    CREATE TEMPORARY TABLE shared_area_map ON COMMIT DROP AS
    SELECT "Id" AS old_id,
           min("Id") OVER (PARTITION BY "DepartmentId", lower("Name")) AS shared_id,
           bool_or("IsActive") OVER (PARTITION BY "DepartmentId", lower("Name")) AS active
    FROM public."sparepart_Area";

    UPDATE public."sparepart_AreaStock" s SET "AreaId" = m.shared_id
    FROM shared_area_map m WHERE s."AreaId" = m.old_id AND m.old_id <> m.shared_id;
    UPDATE public."sparepart_Transaction" t SET "AreaId" = m.shared_id
    FROM shared_area_map m WHERE t."AreaId" = m.old_id AND m.old_id <> m.shared_id;
    UPDATE public."sparepart_Area" a SET "IsActive" = m.active
    FROM shared_area_map m WHERE a."Id" = m.old_id AND m.old_id = m.shared_id
        AND a."IsActive" IS DISTINCT FROM m.active;
    DELETE FROM public."sparepart_Area" a USING shared_area_map m
    WHERE a."Id" = m.old_id AND m.old_id <> m.shared_id;

    DROP INDEX public."ux_sparepart_Area_scope_name";
    ALTER TABLE public."sparepart_Area" DROP COLUMN "StorageId";
    CREATE UNIQUE INDEX "ux_sparepart_Area_scope_name"
        ON public."sparepart_Area" ("DepartmentId", lower("Name"));
END
$migration$;

UPDATE public."app_Function" SET "Description" = '維護部門共用的備品區域'
WHERE "FunctionCode" = 'ASSET.SPARE_PART.AREA' AND "Description" = '依區域管理備品庫存及交易';

COMMIT;
