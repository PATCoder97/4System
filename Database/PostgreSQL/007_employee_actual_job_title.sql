BEGIN;

ALTER TABLE public."hr_EmployeeProfile"
    ADD COLUMN IF NOT EXISTS "ActualJobTitleId" int4
    CONSTRAINT "fk_employee_actual_job_title" REFERENCES public."dm_JobTitle" ("JobTitleId");

CREATE INDEX IF NOT EXISTS "ix_employee_actual_job_title"
    ON public."hr_EmployeeProfile" ("ActualJobTitleId");

COMMIT;
