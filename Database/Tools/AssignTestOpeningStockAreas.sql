BEGIN;
SET LOCAL lock_timeout = '8s';

DO $seed$
DECLARE
    target_department integer;
    verified_rows integer;
BEGIN
    IF current_database() <> 'winform4system_test' THEN
        RAISE EXCEPTION 'This opening-stock allocation is for winform4system_test only';
    END IF;

    LOCK TABLE public."sparepart_Area", public."sparepart_AreaStock",
        public."sparepart_Material", public."sparepart_Transaction" IN SHARE ROW EXCLUSIVE MODE;

    SELECT "DepartmentId" INTO STRICT target_department
    FROM public."dm_Department" WHERE "DepartmentCode" = '4000' AND "IsActive";

    CREATE TEMP TABLE test_opening_area_rows ON COMMIT DROP AS
    SELECT t."Id" AS transaction_id, m."Id" AS material_id, t."Quantity" AS quantity,
           t."AreaId" AS current_area_id, m."QuantityInStorage" AS warehouse_quantity,
           expected.name, u."DisplayName" AS unit_name
    FROM (VALUES ('加熱爐'), ('低速區'), ('高速區'), ('盤元區')) AS expected(name)
    JOIN public."sparepart_Transaction" t ON t."Desc" = '期初庫存匯入（' || expected.name || '）'
    JOIN public."sparepart_Material" m ON m."Id" = t."MaterialId"
    JOIN public."sparepart_Unit" u ON u."Id" = m."IdUnit"
    WHERE m."IdDept" = '4000' AND m."DelTime" IS NULL
      AND t."StorageId" = 2 AND t."TransactionType" = 'in';

    IF (SELECT count(*) FROM test_opening_area_rows) <> 53
        OR (SELECT count(DISTINCT material_id) FROM test_opening_area_rows) <> 53
        OR EXISTS (
            SELECT 1
            FROM (VALUES ('加熱爐', 10), ('低速區', 17), ('高速區', 16), ('盤元區', 10)) AS expected(name, quantity)
            WHERE expected.quantity <> (SELECT count(*) FROM test_opening_area_rows r WHERE r.name = expected.name)
        )
        OR EXISTS (
            SELECT 1
            FROM (VALUES ('PC', 183), ('ST', 39), ('KG', 1200), ('M', 78)) AS expected(unit_name, quantity)
            WHERE expected.quantity IS DISTINCT FROM
                (SELECT sum(r.quantity) FROM test_opening_area_rows r WHERE r.unit_name = expected.unit_name)
        ) THEN
        RAISE EXCEPTION 'Opening transactions differ from the 53 approved Excel rows';
    END IF;

    IF EXISTS (SELECT 1 FROM test_opening_area_rows WHERE current_area_id IS NOT NULL) THEN
        SELECT count(*) INTO verified_rows
        FROM test_opening_area_rows r JOIN public."sparepart_Area" a ON a."Id" = r.current_area_id
        WHERE a."DepartmentId" = target_department AND a."StorageId" = 2 AND a."Name" = r.name;
        IF verified_rows = 53 THEN
            RETURN;
        END IF;
        RAISE EXCEPTION 'Opening transactions are already partially allocated or use unexpected areas';
    END IF;

    IF EXISTS (SELECT 1 FROM test_opening_area_rows WHERE quantity IS DISTINCT FROM warehouse_quantity OR quantity <= 0)
        OR EXISTS (
            SELECT 1 FROM test_opening_area_rows r JOIN public."sparepart_AreaStock" s ON s."MaterialId" = r.material_id
            JOIN public."sparepart_Area" a ON a."Id" = s."AreaId" WHERE a."StorageId" = 2 AND s."Quantity" <> 0
        ) THEN
        RAISE EXCEPTION 'Warehouse stock changed or was already allocated';
    END IF;

    INSERT INTO public."sparepart_Area" ("DepartmentId", "StorageId", "Name")
    SELECT DISTINCT target_department, 2, name FROM test_opening_area_rows
    ON CONFLICT DO NOTHING;

    INSERT INTO public."sparepart_AreaStock" ("MaterialId", "AreaId", "Quantity")
    SELECT r.material_id, a."Id", r.quantity
    FROM test_opening_area_rows r
    JOIN public."sparepart_Area" a ON a."DepartmentId" = target_department AND a."StorageId" = 2
        AND a."Name" = r.name AND a."IsActive";
    GET DIAGNOSTICS verified_rows = ROW_COUNT;
    IF verified_rows <> 53 THEN
        RAISE EXCEPTION 'Could not allocate all 53 opening rows';
    END IF;

    UPDATE public."sparepart_Transaction" t SET "AreaId" = a."Id", "AreaAfterQuantity" = r.quantity
    FROM test_opening_area_rows r
    JOIN public."sparepart_Area" a ON a."DepartmentId" = target_department AND a."StorageId" = 2 AND a."Name" = r.name
    WHERE t."Id" = r.transaction_id;
END
$seed$;

COMMIT;
