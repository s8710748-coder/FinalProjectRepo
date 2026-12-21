-- ==========================================================
-- 1. טבלאות אב (ללא מפתחות זרים)
-- ==========================================================

-- טבלת מדינות / אימפריות היסטוריות (State)
CREATE TABLE States (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StateName NVARCHAR(100) NOT NULL,
    YearsActive NVARCHAR(50) NULL,
    Region NVARCHAR(50) NULL,
    GeneralHistory NVARCHAR(MAX) NULL
);

-- טבלת שלבים במשחק (Level)
CREATE TABLE Levels (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LevelNumber INT NOT NULL UNIQUE,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL
);

-- טבלת דרגות שחקנים (Rank)
CREATE TABLE Ranks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RankName NVARCHAR(50) NOT NULL UNIQUE,
    MinScore INT NOT NULL DEFAULT 0
);

-- ==========================================================
-- 2. טבלאות עם מפתחות זרים (תלויות בטבלאות אב)
-- ==========================================================

-- טבלת משתמשים (User) - מכילה מפתח זר ל-Ranks
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Score INT NOT NULL DEFAULT 0,
    IsAdmin BIT NOT NULL DEFAULT 0,
    JoinDate DATETIME NOT NULL DEFAULT GETDATE(),
    CurrentRankId INT NULL,
    
    CONSTRAINT FK_Users_Ranks FOREIGN KEY (CurrentRankId) 
        REFERENCES Ranks(Id) ON DELETE SET NULL
);

-- טבלת דגלים (Flag) - מכילה מפתחות זרים ל-States ול-Levels
CREATE TABLE Flags (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FlagTitle NVARCHAR(150) NOT NULL,
    ImagePath NVARCHAR(255) NOT NULL,
    CardInfo NVARCHAR(MAX) NULL,
    StateId INT NOT NULL,
    UnlockLevelId INT NOT NULL,
    
    CONSTRAINT FK_Flags_States FOREIGN KEY (StateId) 
        REFERENCES States(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Flags_Levels FOREIGN KEY (UnlockLevelId) 
        REFERENCES Levels(Id) ON DELETE NO ACTION
);

-- ==========================================================
-- 3. טבלת קישור רבים-לרבים (N:M)
-- ==========================================================

-- טבלת איסוף דגלים אישי (UserFlag)
CREATE TABLE UserFlags (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    FlagId INT NOT NULL,
    UnlockedDate DATETIME NOT NULL DEFAULT GETDATE(),
    AttemptsCount INT NOT NULL DEFAULT 1,
    
    CONSTRAINT FK_UserFlags_Users FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserFlags_Flags FOREIGN KEY (FlagId) 
        REFERENCES Flags(Id) ON DELETE CASCADE,
    -- מניעת כפילות: אותו משתמש לא יוכל לפתוח את אותו הדגל פעמיים באלבום
    CONSTRAINT UQ_User_Flag UNIQUE (UserId, FlagId)
);