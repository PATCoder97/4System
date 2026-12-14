BEGIN;

CREATE TABLE IF NOT EXISTS public."hr_EducationLevel" (
    "EducationLevelCode" varchar(30) PRIMARY KEY,
    "DisplayName" varchar(100) NOT NULL,
    "LegacyLabel" varchar(100) NOT NULL UNIQUE,
    "SortOrder" integer NOT NULL
);

INSERT INTO public."hr_EducationLevel" ("EducationLevelCode", "DisplayName", "LegacyLabel", "SortOrder")
VALUES
    ('SECONDARY_GENERAL', '中專一般', '中專一般', 10),
    ('SECONDARY_TECHNICAL', '中專工科', '中專工科', 20),
    ('PUBLIC_UNIVERSITY_GENERAL', '公大學一', '公大學一', 30),
    ('PUBLIC_UNIVERSITY_TECHNICAL', '公大學工', '公大學工', 40),
    ('PRIVATE_UNIVERSITY_GENERAL', '私大學一', '私大學一', 50),
    ('KEY_UNIVERSITY_GENERAL', '重大學一', '重大學一', 60),
    ('KEY_UNIVERSITY_TECHNICAL', '重大學工', '重大學工', 70),
    ('DOCTORATE_TECHNICAL', '博士工科', '博士工科', 80),
    ('HIGH_SCHOOL', '高中', '高中', 90),
    ('COLLEGE_GENERAL', '高專一般', '高専一般', 100),
    ('COLLEGE_TECHNICAL', '高專工科', '高専工科', 110),
    ('JUNIOR_HIGH_SCHOOL', '國中', '國中', 120)
ON CONFLICT ("EducationLevelCode") DO NOTHING;

CREATE TABLE IF NOT EXISTS public."hr_EmployeeDetails" (
    "EmployeeProfileId" bigint PRIMARY KEY REFERENCES public."hr_EmployeeProfile" ("EmployeeProfileId") ON DELETE CASCADE,
    "BirthDate" date,
    "Gender" varchar(1),
    "CitizenId" varchar(50),
    "Nationality" varchar(100),
    "HomeAddress" varchar(300),
    "PersonalPhone" varchar(30),
    "FamilyPhone" varchar(30),
    "EducationLevelCode" varchar(30),
    "SchoolName" varchar(200),
    "JobEffectiveDate" date,
    "PlannedResignDate" date,
    "ComputerName" varchar(100),
    "IpAddress" varchar(45),
    CONSTRAINT "FK_EmployeeDetails_EducationLevel" FOREIGN KEY ("EducationLevelCode")
        REFERENCES public."hr_EducationLevel" ("EducationLevelCode"),
    CONSTRAINT "CK_EmployeeDetails_Gender" CHECK ("Gender" IN ('M', 'F'))
);

COMMIT;
