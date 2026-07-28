/*
CREATE TABLE Applications
(
    ApplicationId INT IDENTITY(1,1) PRIMARY KEY,
    CurrentStep TINYINT NOT NULL DEFAULT 1,
    Status VARCHAR(20) NOT NULL DEFAULT 'Draft',
    CreatedBy INT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedOn DATETIME2 NULL,
    SubmittedOn DATETIME2 NULL
);
GO

CREATE TABLE ApplicationBasicInfo
(
    ApplicationId INT PRIMARY KEY,
    SchemeName NVARCHAR(200),
    BeneficiaryName NVARCHAR(200),
    FatherName NVARCHAR(200),
    MobileNo VARCHAR(15),
    AadhaarNo VARCHAR(20),
    DistrictId INT,
    BlockId INT,
    PanchayatId INT,
    VillageId INT,

    CONSTRAINT FK_BasicInfo_Application
        FOREIGN KEY (ApplicationId)
        REFERENCES Applications(ApplicationId)
        ON DELETE CASCADE
);
GO

CREATE TABLE ApplicationProcessFinance
(
    ApplicationId INT PRIMARY KEY,

    ProcessName NVARCHAR(200),
    EstimatedCost DECIMAL(18,2),
    ApprovedAmount DECIMAL(18,2),
    ReleasedAmount DECIMAL(18,2),
    SanctionDate DATE,
    CompletionDate DATE,

    CONSTRAINT FK_ProcessFinance_Application
        FOREIGN KEY (ApplicationId)
        REFERENCES Applications(ApplicationId)
        ON DELETE CASCADE
);
GO


CREATE TABLE ApplicationPhysicalProgress
(
    ApplicationId INT PRIMARY KEY,

    PhysicalProgressPercentage DECIMAL(5,2),
    WomenBeneficiaries INT,
    HouseholdCount INT,
    Remarks NVARCHAR(500),

    CONSTRAINT FK_PhysicalProgress_Application
        FOREIGN KEY (ApplicationId)
        REFERENCES Applications(ApplicationId)
);
GO


CREATE TABLE ApplicationAssetBeneficiary
(
    ApplicationId INT PRIMARY KEY,

    AssetType NVARCHAR(100),
    AssetName NVARCHAR(200),
    BeneficiaryCategory NVARCHAR(100),
    BeneficiaryCount INT,

    CONSTRAINT FK_Asset_Application
        FOREIGN KEY (ApplicationId)
        REFERENCES Applications(ApplicationId)
);
GO


CREATE TABLE ApplicationPhotosGeo
(
    ApplicationId INT PRIMARY KEY,

    Photo1 NVARCHAR(500),
    Photo2 NVARCHAR(500),
    Latitude DECIMAL(10,7),
    Longitude DECIMAL(10,7),

    CONSTRAINT FK_Photos_Application
        FOREIGN KEY (ApplicationId)
        REFERENCES Applications(ApplicationId)
);
GO
*/

