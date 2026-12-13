USE [master]
GO
/****** Object:  Database [cricket_db]    Script Date: 12/12/2026 12:29:51 PM ******/
CREATE DATABASE [cricket_db]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'cricket_db', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\cricket_db.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'cricket_db_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\cricket_db_log.ldf' , SIZE = 73728KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [cricket_db] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [cricket_db].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [cricket_db] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [cricket_db] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [cricket_db] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [cricket_db] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [cricket_db] SET ARITHABORT OFF 
GO
ALTER DATABASE [cricket_db] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [cricket_db] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [cricket_db] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [cricket_db] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [cricket_db] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [cricket_db] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [cricket_db] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [cricket_db] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [cricket_db] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [cricket_db] SET  ENABLE_BROKER 
GO
ALTER DATABASE [cricket_db] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [cricket_db] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [cricket_db] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [cricket_db] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [cricket_db] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [cricket_db] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [cricket_db] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [cricket_db] SET RECOVERY FULL 
GO
ALTER DATABASE [cricket_db] SET  MULTI_USER 
GO
ALTER DATABASE [cricket_db] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [cricket_db] SET DB_CHAINING OFF 
GO
ALTER DATABASE [cricket_db] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [cricket_db] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [cricket_db] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [cricket_db] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'cricket_db', N'ON'
GO
ALTER DATABASE [cricket_db] SET QUERY_STORE = ON
GO
ALTER DATABASE [cricket_db] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [cricket_db]
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetMatchScorecard]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetMatchScorecard]
(
    @matchID INT
)
RETURNS @scorecardTable TABLE
(
    matchID INT,
    inningsNumber INT,
    battingTeam VARCHAR(100),
    runs INT,
    wickets INT,
    overs DECIMAL(3,1)
)
AS
BEGIN
    INSERT INTO @scorecardTable
    SELECT 
        MS.matchID,
        MS.inningsNumber,
        T.teamName,
        MS.runsScored,
        MS.wicketsLost,
        MS.oversBowled
    FROM MATCH_SCORES MS
    INNER JOIN TEAMS T ON MS.teamID = T.teamID
    WHERE MS.matchID = @matchID;

    RETURN;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPlayerAge]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetPlayerAge]
(
    @playerID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @dob DATE;
    DECLARE @age INT = 0;

    SELECT @dob = dateOfBirth FROM PLAYERS WHERE playerID = @playerID;

    IF @dob IS NOT NULL
    BEGIN
        SET @age = DATEDIFF(YEAR, @dob, GETDATE()) - 
                   CASE WHEN (MONTH(@dob) > MONTH(GETDATE())) OR (MONTH(@dob) = MONTH(GETDATE()) AND DAY(@dob) > DAY(GETDATE())) THEN 1 ELSE 0 END;
    END

    RETURN @age;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPlayerCareerStats]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetPlayerCareerStats]
(
    @playerID INT
)
RETURNS @statsTable TABLE
(
    playerID INT,
    playerName VARCHAR(100),
    matchesPlayed INT,
    totalRuns INT,
    highestScore INT,
    totalWickets INT,
    totalCatches INT,
    strikeRate DECIMAL(6,2),
    economyRate DECIMAL(5,2)
)
AS
BEGIN
    DECLARE @name VARCHAR(100);
    DECLARE @matches INT;
    DECLARE @runs INT;
    DECLARE @highScore INT;
    DECLARE @wickets INT;
    DECLARE @catches INT;

    SELECT @name = CONCAT(firstName, ' ', lastName) FROM PLAYERS WHERE playerID = @playerID;

    SELECT 
        @matches = COUNT(matchID),
        @runs = ISNULL(SUM(runsScored), 0),
        @highScore = ISNULL(MAX(runsScored), 0),
        @wickets = ISNULL(SUM(wicketsTaken), 0),
        @catches = ISNULL(SUM(catchesTaken), 0)
    FROM PLAYER_MATCH_PERFORMANCES
    WHERE playerID = @playerID;

    INSERT INTO @statsTable
    VALUES (
        @playerID,
        @name,
        ISNULL(@matches, 0),
        @runs,
        @highScore,
        @wickets,
        @catches,
        dbo.fn_GetPlayerStrikeRate(@playerID),
        dbo.fn_GetPlayerEconomyRate(@playerID)
    );

    RETURN;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPlayerEconomyRate]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetPlayerEconomyRate]
(
    @playerID INT
)
RETURNS DECIMAL(5,2)
AS
BEGIN
    DECLARE @totalRunsConceded INT;
    DECLARE @totalOvers DECIMAL(6,1);
    DECLARE @economyRate DECIMAL(5,2) = 0.00;

    SELECT 
        @totalRunsConceded = SUM(runsConceded),
        @totalOvers = SUM(oversBowled)
    FROM PLAYER_MATCH_PERFORMANCES
    WHERE playerID = @playerID;

    IF @totalOvers IS NOT NULL AND @totalOvers > 0
    BEGIN
        SET @economyRate = CONVERT(DECIMAL(10,2), @totalRunsConceded) / @totalOvers;
    END

    RETURN @economyRate;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetPlayerStrikeRate]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetPlayerStrikeRate]
(
    @playerID INT
)
RETURNS DECIMAL(6,2)
AS
BEGIN
    DECLARE @totalRuns INT;
    DECLARE @totalBalls INT;
    DECLARE @strikeRate DECIMAL(6,2) = 0.00;

    SELECT 
        @totalRuns = SUM(runsScored),
        @totalBalls = SUM(ballsFaced)
    FROM PLAYER_MATCH_PERFORMANCES
    WHERE playerID = @playerID;

    IF @totalBalls IS NOT NULL AND @totalBalls > 0
    BEGIN
        SET @strikeRate = (CONVERT(DECIMAL(10,2), @totalRuns) / @totalBalls) * 100.00;
    END

    RETURN @strikeRate;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTeamPerformanceSummary]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetTeamPerformanceSummary]()
RETURNS @retTable TABLE
(
    teamID INT,
    teamName VARCHAR(100),
    totalMatches INT,
    wins INT,
    losses INT,
    drawsOrAbandoned INT
)
AS
BEGIN
    INSERT INTO @retTable
    SELECT 
        T.teamID,
        T.teamName,
        COUNT(M.matchID) AS totalMatches,
        SUM(CASE WHEN M.winnerTeamID = T.teamID THEN 1 ELSE 0 END) AS wins,
        SUM(CASE WHEN M.matchStatus = 'Completed' AND M.winnerTeamID IS NOT NULL AND M.winnerTeamID <> T.teamID THEN 1 ELSE 0 END) AS losses,
        SUM(CASE WHEN M.matchStatus = 'Abandoned' THEN 1 ELSE 0 END) AS drawsOrAbandoned
    FROM TEAMS T
    LEFT JOIN MATCHES M ON T.teamID = M.team1ID OR T.teamID = M.team2ID
    GROUP BY T.teamID, T.teamName;

    RETURN;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTeamWinsCount]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetTeamWinsCount]
(
    @teamID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @winCount INT = 0;

    SELECT @winCount = COUNT(*)
    FROM MATCHES
    WHERE winnerTeamID = @teamID AND matchStatus = 'Completed';

    RETURN @winCount;
END;
GO
/****** Object:  Table [dbo].[PLAYERS]    Script Date: 12/12/2026 12:29:54 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PLAYERS](
	[playerID] [int] IDENTITY(1,1) NOT NULL,
	[teamID] [int] NULL,
	[firstName] [varchar](50) NOT NULL,
	[lastName] [varchar](50) NOT NULL,
	[role] [varchar](30) NULL,
	[battingStyle] [varchar](30) NULL,
	[bowlingStyle] [varchar](30) NULL,
	[dateOfBirth] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[playerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetTeamRoster]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE  FUNCTION [dbo].[fn_GetTeamRoster]
(
    @teamID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        P.playerID,
        CONCAT(P.firstName, ' ', P.lastName) AS fullName,
        P.role,
        P.battingStyle,
        P.bowlingStyle,
        dbo.fn_GetPlayerAge(P.playerID) AS age
    FROM PLAYERS P
    WHERE P.teamID = @teamID
);
GO
/****** Object:  Table [dbo].[TEAMS]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TEAMS](
	[teamID] [int] IDENTITY(1,1) NOT NULL,
	[teamName] [varchar](100) NOT NULL,
	[coachName] [varchar](100) NULL,
	[homeGround] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[teamID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[teamName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MATCHES]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MATCHES](
	[matchID] [int] IDENTITY(1,1) NOT NULL,
	[team1ID] [int] NOT NULL,
	[team2ID] [int] NOT NULL,
	[venueID] [int] NOT NULL,
	[matchDate] [datetime] NOT NULL,
	[matchStatus] [varchar](20) NULL,
	[winnerTeamID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[matchID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetVenueSchedule]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   FUNCTION [dbo].[fn_GetVenueSchedule]
(
    @venueID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        M.matchID,
        T1.teamName AS team1,
        T2.teamName AS team2,
        M.matchDate,
        M.matchStatus
    FROM MATCHES M
    INNER JOIN TEAMS T1 ON M.team1ID = T1.teamID
    INNER JOIN TEAMS T2 ON M.team2ID = T2.teamID
    WHERE M.venueID = @venueID
);
GO
/****** Object:  Table [dbo].[PLAYER_MATCH_PERFORMANCES]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PLAYER_MATCH_PERFORMANCES](
	[performanceID] [int] IDENTITY(1,1) NOT NULL,
	[matchID] [int] NOT NULL,
	[playerID] [int] NOT NULL,
	[runsScored] [int] NULL,
	[ballsFaced] [int] NULL,
	[fours] [int] NULL,
	[sixes] [int] NULL,
	[oversBowled] [decimal](3, 1) NULL,
	[runsConceded] [int] NULL,
	[wicketsTaken] [int] NULL,
	[catchesTaken] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[performanceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[matchID] ASC,
	[playerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  UserDefinedFunction [dbo].[fn_GetMatchTopBowlers]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE FUNCTION [dbo].[fn_GetMatchTopBowlers]
(
    @matchID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT TOP 5
        P.playerID,
        CONCAT(P.firstName, ' ', P.lastName) AS playerName,
        T.teamName,
        PP.wicketsTaken,
        PP.runsConceded,
        PP.oversBowled
    FROM PLAYER_MATCH_PERFORMANCES PP
    INNER JOIN PLAYERS P ON PP.playerID = P.playerID
    LEFT JOIN TEAMS T ON P.teamID = T.teamID
    WHERE PP.matchID = @matchID
    ORDER BY PP.wicketsTaken DESC, PP.runsConceded ASC
);
GO
/****** Object:  Table [dbo].[MATCH_SCORES]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MATCH_SCORES](
	[scoreID] [int] IDENTITY(1,1) NOT NULL,
	[matchID] [int] NOT NULL,
	[teamID] [int] NOT NULL,
	[inningsNumber] [int] NULL,
	[runsScored] [int] NULL,
	[wicketsLost] [int] NULL,
	[oversBowled] [decimal](3, 1) NULL,
PRIMARY KEY CLUSTERED 
(
	[scoreID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[matchID] ASC,
	[inningsNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[USERS]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USERS](
	[userID] [int] IDENTITY(1,1) NOT NULL,
	[username] [varchar](50) NOT NULL,
	[passwordHash] [varchar](255) NOT NULL,
	[fullName] [varchar](100) NOT NULL,
	[role] [varchar](20) NULL,
	[createdAt] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[userID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[VENUES]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[VENUES](
	[venueID] [int] IDENTITY(1,1) NOT NULL,
	[venueName] [varchar](100) NOT NULL,
	[city] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[venueID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MATCH_SCORES] ADD  DEFAULT ((0)) FOR [runsScored]
GO
ALTER TABLE [dbo].[MATCH_SCORES] ADD  DEFAULT ((0)) FOR [wicketsLost]
GO
ALTER TABLE [dbo].[MATCH_SCORES] ADD  DEFAULT ((0.0)) FOR [oversBowled]
GO
ALTER TABLE [dbo].[MATCHES] ADD  DEFAULT ('scheduled') FOR [matchStatus]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [runsScored]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [ballsFaced]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [fours]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [sixes]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0.0)) FOR [oversBowled]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [runsConceded]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [wicketsTaken]
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES] ADD  DEFAULT ((0)) FOR [catchesTaken]
GO
ALTER TABLE [dbo].[USERS] ADD  DEFAULT ('admin') FOR [role]
GO
ALTER TABLE [dbo].[USERS] ADD  DEFAULT (getdate()) FOR [createdAt]
GO
ALTER TABLE [dbo].[MATCH_SCORES]  WITH CHECK ADD FOREIGN KEY([matchID])
REFERENCES [dbo].[MATCHES] ([matchID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[MATCH_SCORES]  WITH CHECK ADD FOREIGN KEY([teamID])
REFERENCES [dbo].[TEAMS] ([teamID])
GO
ALTER TABLE [dbo].[MATCHES]  WITH CHECK ADD FOREIGN KEY([team1ID])
REFERENCES [dbo].[TEAMS] ([teamID])
GO
ALTER TABLE [dbo].[MATCHES]  WITH CHECK ADD FOREIGN KEY([team2ID])
REFERENCES [dbo].[TEAMS] ([teamID])
GO
ALTER TABLE [dbo].[MATCHES]  WITH CHECK ADD FOREIGN KEY([venueID])
REFERENCES [dbo].[VENUES] ([venueID])
GO
ALTER TABLE [dbo].[MATCHES]  WITH CHECK ADD FOREIGN KEY([winnerTeamID])
REFERENCES [dbo].[TEAMS] ([teamID])
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES]  WITH CHECK ADD FOREIGN KEY([matchID])
REFERENCES [dbo].[MATCHES] ([matchID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PLAYER_MATCH_PERFORMANCES]  WITH CHECK ADD FOREIGN KEY([playerID])
REFERENCES [dbo].[PLAYERS] ([playerID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PLAYERS]  WITH CHECK ADD FOREIGN KEY([teamID])
REFERENCES [dbo].[TEAMS] ([teamID])
ON DELETE SET NULL
GO
ALTER TABLE [dbo].[MATCH_SCORES]  WITH CHECK ADD CHECK  (([wicketsLost]>=(0) AND [wicketsLost]<=(10)))
GO
ALTER TABLE [dbo].[MATCHES]  WITH CHECK ADD CHECK  (([matchStatus]='Abandoned' OR [matchStatus]='Completed' OR [matchStatus]='In-Progress' OR [matchStatus]='Scheduled'))
GO
ALTER TABLE [dbo].[PLAYERS]  WITH CHECK ADD CHECK  (([role]='Wicket-Keeper' OR [role]='All-Rounder' OR [role]='Bowler' OR [role]='Batsman'))
GO
/****** Object:  StoredProcedure [dbo].[AddPlayer]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE Procedure [dbo].[AddPlayer]
    @teamID INT = NULL,
    @firstName VARCHAR(50),
    @lastName VARCHAR(50),
    @role VARCHAR(30),
    @battingStyle VARCHAR(30),
    @bowlingStyle VARCHAR(30),
    @dateOfBirth DATE
AS
BEGIN
    
        IF @teamID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM TEAMS WHERE teamID = @teamID)
        BEGIN
            Print('Error: Referenced TeamID does not exist.');
           
        END

        IF @role NOT IN ('Batsman', 'Bowler', 'All-Rounder', 'Wicket-Keeper')
        BEGIN
            Print('Error: Invalid player role. Must be Batsman, Bowler, All-Rounder, or Wicket-Keeper.');
            RETURN;
        END

        INSERT INTO PLAYERS (teamID, firstName, lastName, role, battingStyle, bowlingStyle, dateOfBirth)
        VALUES (@teamID, @firstName, @lastName, @role, @battingStyle, @bowlingStyle, @dateOfBirth);

        PRINT 'Player successfully added.';
    
END;
GO
/****** Object:  StoredProcedure [dbo].[AddTeam]    Script Date: 12/12/2026 12:29:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE  PROCEDURE [dbo].[UpdateMatchStatus]
    @matchID INT,
    @status VARCHAR(20)
AS
BEGIN
    
        IF NOT EXISTS (SELECT 1 FROM MATCHES WHERE matchID = @matchID)
        BEGIN
             Print('Error: Match ID does not exist.');
            
        END

        IF @status NOT IN ('Scheduled', 'In-Progress', 'Completed', 'Abandoned')
        BEGIN
            Print('Error: Invalid match status value.');
            
        END

        UPDATE MATCHES SET matchStatus = @status WHERE matchID = @matchID;
        PRINT 'Match status updated successfully.';
    
END;
GO
USE [master]
GO
ALTER DATABASE [cricket_db] SET  READ_WRITE 
GO




