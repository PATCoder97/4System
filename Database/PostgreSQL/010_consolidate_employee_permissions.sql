BEGIN;

UPDATE public."app_Function"
SET "IsVisible" = false
WHERE "FunctionCode" = 'SYSTEM.USER.PERMISSION'
  AND "NavigationTarget" = 'EmployeePermissionView'
  AND "IsVisible"
  AND EXISTS (
      SELECT 1 FROM public."app_Function"
      WHERE "FunctionCode" = 'SYSTEM.USER' AND "NavigationTarget" = 'EmployeeManagementView'
        AND "IsActive" AND "IsVisible"
  );

COMMIT;
