print '' print '*** using database soccerleague_db'
GO
USE [soccerleague_db];
GO

/*	=======================================================================================
		Beginning Stored procedures for CREATE for tables
	======================================================================================= */
print '' print '*** CREATE'

print '' print '*** creating procedure sp_insert_team SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_team]
	(
	@UserID			[int],
	@Name			[nvarchar](255),
	@City			[nvarchar](255),
	@State			[nvarchar](255),
	@Country		[nvarchar](255)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Team]
			([UserID], [Name], [City], [State], [Country])
		VALUES
			(@UserID, @Name, @City, @State, @Country)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_positiontype SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_positiontype]
	(
	@PositionTypeID			[nvarchar](255),
	@Description			[nvarchar](255)
	)
AS
	BEGIN
		INSERT INTO [dbo].[PositionType]
			([PositionTypeID], [Description])
		VALUES
			(@PositionTypeID, @Description)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_position SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_position]
	(
	@PositionID			[nvarchar](255),
	@Description		[nvarchar](255)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Position]
			([PositionID], [Description])
		VALUES
			(@PositionID, @Description)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_player_by_teamid SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_player_by_teamid]
	(
	@TeamID				[int],
	@PositionID			[nvarchar](255),
	@PositionTypeID		[nvarchar](255),
	@GivenName			[nvarchar](255),
	@FamilyName			[nvarchar](255),
	@Age				[int],
	@JerseyNumber		[nvarchar](3)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Player]
			([TeamID], [PositionID], [PositionTypeID], [GivenName], [FamilyName], [Age], [JerseyNumber])
		VALUES
			(@TeamID, @PositionID, @PositionTypeID, @GivenName, @FamilyName, @Age, @JerseyNumber)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_tournament SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_tournament]
	(
	@Name				[nvarchar](255),
	@Description		[nvarchar](255),
	@Active				[bit]
	)
AS
	BEGIN
		INSERT INTO [dbo].[Tournament]
			([Name], [Description], [Active])
		VALUES
			(@Name, @Description, @Active)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_location SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_location]
	(
	@Name				[nvarchar](255),
	@City				[nvarchar](255),
	@State				[nvarchar](255),
	@Country			[nvarchar](255),
	@Description		[nvarchar](255),
	@Active				[bit]
	)
AS
	BEGIN
		INSERT INTO [dbo].[Location]
			([Name], [City], [State], [Country], [Description], [Active])
		VALUES
			(@Name, @City, @State, @Country, @Description, @Active)
		RETURN 	@@ROWCOUNT
	END
GO

print '' print '*** creating procedure sp_insert_match SP'
GO
CREATE PROCEDURE [dbo].[sp_insert_match]
	(
	@LocationName		[nvarchar](255),
	@TournamentName		[nvarchar](255),
	@TeamOneName		[nvarchar](255),
	@TeamTwoName		[nvarchar](255),
	@MatchDate			[DATE],
	@ScoreOne			[int],
	@ScoreTwo			[int]
	)
AS
	BEGIN
		DECLARE @LocationID [int], @TournamentID [int], @TeamOneID [int], @TeamTwoID [int]
		
		SELECT	@LocationID = [LocationID] FROM [Location] WHERE [Name] = @LocationName;
		SELECT	@TournamentID = [TournamentID] FROM [Tournament] WHERE [Name] = @TournamentName;
		SELECT @TeamOneID = [TeamID] FROM [Team] WHERE [Name] = @TeamOneName;
		SELECT @TeamTwoID = [TeamID] FROM [Team] WHERE [Name] = @TeamTwoName;
		
		INSERT INTO [dbo].[Match]
			([LocationID], [TournamentID], [TeamOne], [TeamTwo], [Date], [ScoreOne], [ScoreTwo])
		VALUES
			(@LocationID, @TournamentID, @TeamOneID, @TeamTwoID, @MatchDate, @ScoreOne, @ScoreTwo)
		RETURN 	@@ROWCOUNT
	END
GO

/*	=======================================================================================
		End of Stored procedures for CREATE for tables
		Beginning Stored procedures for SELECT ALL from tables
	======================================================================================= */
print '' print '*** SELECT'

print '' print '*** creating procedure sp_select_all_teams SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_teams]

AS
	BEGIN
		SELECT [TeamID], [UserID], [Name], [City], [State], [Country], [Active]
		FROM [Team]
	END
GO

print '' print '*** creating procedure sp_select_team_by_teamid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_team_by_teamid]
	(
		@TeamID			[int]
	)
AS
	BEGIN
		SELECT		[TeamID], [UserID], [Name], [City], [State], [Country], [Active]
		FROM		[Team]
		WHERE		[TeamID] = @TeamID
	END
GO



print '' print '*** creating procedure sp_select_all_positiontypes SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_positiontypes]

AS
	BEGIN
		SELECT [PositionTypeID], [Description]
		FROM [PositionType]
	END
GO

print '' print '*** creating procedure sp_select_all_positions SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_positions]

AS
	BEGIN
		SELECT [PositionID], [Description]
		FROM [Position]
	END
GO

print '' print '*** creating procedure sp_select_position_by_positiontypeid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_position_by_positiontypeid]
	(
		@PositionTypeID			[nvarchar](255)
	)
AS
	BEGIN
		SELECT		[PositionTypeID], [Description]
		FROM		[PositionType]
		WHERE		[PositionTypeID] = @PositionTypeID
	END
GO

print '' print '*** creating procedure sp_select_position_by_positionid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_position_by_positionid]
	(
		@PositionID			[nvarchar](255)
	)
AS
	BEGIN
		SELECT		[PositionID], [Description]
		FROM		[Position]
		WHERE		[PositionID] = @PositionID
	END
GO

print '' print '*** creating procedure sp_select_players_by_teamid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_players_by_teamid]
	(
		@TeamID			[int]
	)
AS
	BEGIN
		SELECT		[PlayerID], [Player].[TeamID], [Team].[Name], [Player].[PositionID], [Player].[PositionTypeID], [GivenName], [FamilyName], [Age], [JerseyNumber], [Player].[Active]
		FROM		[Player]
		INNER JOIN	[Position]
		ON 			[Player].[PositionID] = [Position].[PositionID]
		INNER JOIN	[PositionType]
		ON			[Player].[PositionTypeID] = [PositionType].[PositionTypeID]
		INNER JOIN	[Team]
		ON			[Player].[TeamID] = [Team].[TeamID]
		WHERE		[Team].[TeamID] = @TeamID
	END
GO

print '' print '*** creating procedure sp_select_player_by_playerid_teamid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_player_by_playerid_teamid]
	(
		@PlayerID		[int],
		@TeamID			[int]
	)
AS
	BEGIN
		SELECT		[PlayerID], [TeamID], [Player].[PositionID], [Player].[PositionTypeID], [GivenName], [FamilyName], [Age], [JerseyNumber], [Active]
		FROM		[Player]
		INNER JOIN	[Position]
		ON 			[Player].[PositionID] = [Position].[PositionID]
		INNER JOIN	[PositionType]
		ON			[Player].[PositionTypeID] = [PositionType].[PositionTypeID]
		WHERE		[PlayerID] = @PlayerID
		AND			[TeamID] = @TeamID
	END
GO


print '' print '*** creating procedure sp_select_all_tournaments SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_tournaments]

AS
	BEGIN
		SELECT [TournamentID], [Name], [Description], [Active]
		FROM [Tournament]
	END
GO

print '' print '*** creating procedure sp_select_tournament_by_tournamentid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_tournament_by_tournamentid]
	(
		@TournamentID		[int]
	)
AS
	BEGIN
		SELECT		[TournamentID], [Name], [Description], [Active]
		FROM		[Tournament]
		WHERE		[TournamentID] = @TournamentID
	END
GO

print '' print '*** creating procedure sp_select_all_locations SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_locations]

AS
	BEGIN
		SELECT [LocationID], [Name], [City], [State], [Country], [Description], [Active]
		FROM [Location]
	END
GO

print '' print '*** creating procedure sp_select_location_by_locationid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_location_by_locationid]
	(
		@LocationID		[int]
	)
AS
	BEGIN
		SELECT [LocationID], [Name], [City], [State], [Country], [Description], [Active]
		FROM [Location]
		WHERE [LocationID] = @LocationID
	END
GO


print '' print '*** creating procedure sp_select_all_matches SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_all_matches]
AS
	BEGIN
		SELECT 
			[Match].[MatchID],
			[Match].[LocationID],
			[Match].[TournamentID],
			[Match].[TeamOne],
			[Match].[TeamTwo],
			[Match].[Date],
			[Match].[ScoreOne],
			[Match].[ScoreTwo],
			[Location].[Name] AS LocationName,
			[Tournament].[Name] AS TournamentName,
			TeamOneTable.[Name] AS TeamOneName,
			TeamTwoTable.[Name] AS TeamTwoName
		FROM 
			[Match]
		INNER JOIN 
			[Location] ON [Match].[LocationID] = [Location].[LocationID]
		INNER JOIN 
			[Tournament] ON [Match].[TournamentID] = [Tournament].[TournamentID]
		INNER JOIN 
			[Team] AS TeamOneTable ON [Match].[TeamOne] = TeamOneTable.[TeamID]
		INNER JOIN 
			[Team] AS TeamTwoTable ON [Match].[TeamTwo] = TeamTwoTable.[TeamID]
		ORDER BY 
			[Match].[Date] ASC
	END
GO

print '' print '*** creating procedure sp_select_matches_by_teamid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_matches_by_teamid]
(
	@TeamID		[int]
)
AS
	BEGIN
		SELECT 
			[Match].[MatchID],
			[Match].[LocationID],
			[Match].[TournamentID],
			[Match].[TeamOne],
			[Match].[TeamTwo],
			[Match].[Date],
			[Match].[ScoreOne],
			[Match].[ScoreTwo],
			[Location].[Name] AS LocationName,
			[Tournament].[Name] AS TournamentName,
			TeamOneTable.[Name] AS TeamOneName,
			TeamTwoTable.[Name] AS TeamTwoName
		FROM 
			[Match]
		INNER JOIN 
			[Location] ON [Match].[LocationID] = [Location].[LocationID]
		INNER JOIN 
			[Tournament] ON [Match].[TournamentID] = [Tournament].[TournamentID]
		INNER JOIN 
			[Team] AS TeamOneTable ON [Match].[TeamOne] = TeamOneTable.[TeamID]
		INNER JOIN 
			[Team] AS TeamTwoTable ON [Match].[TeamTwo] = TeamTwoTable.[TeamID]
		WHERE [Match].[TeamOne] = @TeamID OR [Match].[TeamTwo] = @TeamID
	END
GO

print '' print '*** creating procedure sp_select_matches_by_matchid SP'
GO 
CREATE PROCEDURE [dbo].[sp_select_matches_by_matchid]
(
	@MatchID		[int]
)
AS
	BEGIN
		SELECT 
			[Match].[MatchID],
			[Match].[LocationID],
			[Match].[TournamentID],
			[Match].[TeamOne],
			[Match].[TeamTwo],
			[Match].[Date],
			[Match].[ScoreOne],
			[Match].[ScoreTwo],
			[Location].[Name] AS LocationName,
			[Tournament].[Name] AS TournamentName,
			TeamOneTable.[Name] AS TeamOneName,
			TeamTwoTable.[Name] AS TeamTwoName
		FROM 
			[Match]
		INNER JOIN 
			[Location] ON [Match].[LocationID] = [Location].[LocationID]
		INNER JOIN 
			[Tournament] ON [Match].[TournamentID] = [Tournament].[TournamentID]
		INNER JOIN 
			[Team] AS TeamOneTable ON [Match].[TeamOne] = TeamOneTable.[TeamID]
		INNER JOIN 
			[Team] AS TeamTwoTable ON [Match].[TeamTwo] = TeamTwoTable.[TeamID]
		WHERE [Match].[MatchID] = @MatchID
	END
GO

/*	=======================================================================================
		End of Stored procedures for SELECT from tables
		Beginning Stored procedures for UPDATING for tables
	======================================================================================= */
print '' print '*** UPDATING'

print '' print '*** creating procecdure sp_update_team_by_teamid SP'
GO
CREATE PROCEDURE [dbo].[sp_update_team_by_teamid]
(
	@TeamID			[int],
	@UserID			[int],
	@OldName		[nvarchar](255),
	@OldCity		[nvarchar](255),
	@OldState		[nvarchar](255),
	@OldCountry		[nvarchar](255),
	@OldActive		[bit],
	@NewName		[nvarchar](255),
	@NewCity		[nvarchar](255),
	@NewState		[nvarchar](255),
	@NewCountry		[nvarchar](255),
	@NewActive		[bit]
)
AS
	BEGIN
		UPDATE		[dbo].[Team]
			SET		[Name] = @NewName,
					[City] = @NewCity,
					[State] = @NewState,
					[Country] = @NewCountry,
					[Active] = @NewActive
			WHERE	[Name] = @OldName
			AND		[City] = @OldCity
			AND		[State] = @OldState
			AND		[Country] = @OldCountry
			AND		[Active] = @OldActive
			AND		[TeamID] = @TeamID
			AND		[UserID] = @UserID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** creating procecdure sp_update_player_by_playerid_teamid SP'
GO
CREATE PROCEDURE [dbo].[sp_update_player_by_playerid_teamid]
(
	@PlayerID				[int],
	@TeamID					[int],
	@OldPositionID			[nvarchar](255),
	@OldPositionTypeID		[nvarchar](255),
	@OldGivenName			[nvarchar](255),
	@OldFamilyName			[nvarchar](255),
	@OldAge					[int],
	@OldJerseyNumber		[nvarchar](3),
	@OldActive				[bit],
	@NewPositionID			[nvarchar](255),
	@NewPositionTypeID		[nvarchar](255),
	@NewGivenName			[nvarchar](255),
	@NewFamilyName			[nvarchar](255),
	@NewAge					[int],
	@NewJerseyNumber		[nvarchar](255),
	@NewActive				[bit]
)
AS
	BEGIN
		UPDATE		[dbo].[Player]
			SET		[PositionID] = @NewPositionID,
					[PositionTypeID] = @NewPositionTypeID,
					[GivenName] = @NewGivenName,
					[FamilyName] = @NewFamilyName,
					[Age] = @NewAge,
					[JerseyNumber] = @NewJerseyNumber,
					[Active] = @NewActive
			WHERE	[PositionID] = @OldPositionID
			AND		[PositionTypeID] = @OldPositionTypeID
			AND		[GivenName] = @OldGivenName
			AND		[FamilyName] = @OldFamilyName
			AND		[Age] = @OldAge
			AND		[JerseyNumber] = @OldJerseyNumber
			AND		[Active] = @OldActive
			AND		[PlayerID] = @PlayerID
			AND		[TeamID] = @TeamID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** creating procecdure sp_update_tournament_by_tournamentid SP'
GO
CREATE PROCEDURE [dbo].[sp_update_tournament_by_tournamentid]
(
	@TournamentID		[int],
	@OldName			[nvarchar](255),
	@OldDescription		[nvarchar](255),
	@OldActive			[bit],
	@NewName			[nvarchar](255),
	@NewDescription		[nvarchar](255),
	@NewActive			[bit]
)
AS
	BEGIN
		UPDATE		[dbo].[Tournament]
			SET		[Name] = @NewName,
					[Description] = @NewDescription,
					[Active] = @NewActive
			WHERE	[Name] = @OldName
			AND		[Description] = @OldDescription
			AND		[Active] = @OldActive
			AND		[TournamentID] = @TournamentID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** creating procecdure sp_update_location_by_locationid SP'
GO
CREATE PROCEDURE [dbo].[sp_update_location_by_locationid]
(
	@LocationID			[int],
	@OldName			[nvarchar](255),
	@OldCity			[nvarchar](255),
	@OldState			[nvarchar](255),
	@OldCountry			[nvarchar](255),
	@OldDescription		[nvarchar](255),
	@OldActive			[bit],
	@NewName			[nvarchar](255),
	@NewCity			[nvarchar](255),
	@NewState			[nvarchar](255),
	@NewCountry			[nvarchar](255),
	@NewDescription		[nvarchar](255),
	@NewActive			[bit]
)
AS
	BEGIN
		UPDATE		[dbo].[Location]
			SET		[Name] = @NewName,
					[City] = @NewCity,
					[State] = @NewState,
					[Country] = @NewCountry,
					[Description] = @NewDescription,
					[Active] = @NewActive
			WHERE	[Name] = @OldName
			AND		[City] = @OldCity
			AND		[State] = @OldState
			AND		[Country] = @OldCountry
			AND		[Description] = @OldDescription
			AND		[Active] = @OldActive
			AND		[LocationID] = @LocationID
		RETURN @@ROWCOUNT
	END
GO

PRINT '' PRINT '*** creating procedure sp_update_match_by_matchid SP'
GO
CREATE PROCEDURE [dbo].[sp_update_match_by_matchid]
(
    @MatchID           		[int],
    @OldLocationName      	[nvarchar](255),
    @OldTournamentName    	[nvarchar](255),
    @OldTeamOneName       	[nvarchar](255),
    @OldTeamTwoName       	[nvarchar](255),
    @OldMatchDate         	[DATE],
    @OldScoreOne          	[int],
    @OldScoreTwo          	[int],
	@NewLocationName      	[nvarchar](255),
    @NewTournamentName    	[nvarchar](255),
    @NewTeamOneName       	[nvarchar](255),
    @NewTeamTwoName       	[nvarchar](255),
    @NewMatchDate         	[DATE],
    @NewScoreOne          	[int],
    @NewScoreTwo          	[int]
)
AS
	BEGIN
		DECLARE 
			@OldLocationID INT, 
			@OldTournamentID INT, 
			@OldTeamOneID INT, 
			@OldTeamTwoID INT,
			@NewLocationID INT, 
			@NewTournamentID INT, 
			@NewTeamOneID INT, 
			@NewTeamTwoID INT;

		SELECT @OldLocationID = [LocationID] FROM [Location] WHERE [Name] = @OldLocationName;
		SELECT @OldTournamentID = [TournamentID] FROM [Tournament] WHERE [Name] = @OldTournamentName;
		SELECT @OldTeamOneID = [TeamID] FROM [Team] WHERE [Name] = @OldTeamOneName;
		SELECT @OldTeamTwoID = [TeamID] FROM [Team] WHERE [Name] = @OldTeamTwoName;
		SELECT @NewLocationID = [LocationID] FROM [Location] WHERE [Name] = @NewLocationName;
		SELECT @NewTournamentID = [TournamentID] FROM [Tournament] WHERE [Name] = @NewTournamentName;
		SELECT @NewTeamOneID = [TeamID] FROM [Team] WHERE [Name] = @NewTeamOneName;
		SELECT @NewTeamTwoID = [TeamID] FROM [Team] WHERE [Name] = @NewTeamTwoName;

		UPDATE [dbo].[Match]
			SET 
					[LocationID] = @NewLocationID,
					[TournamentID] = @NewTournamentID,
					[TeamOne] = @NewTeamOneID,
					[TeamTwo] = @NewTeamTwoID,
					[Date] = @NewMatchDate,
					[ScoreOne] = @NewScoreOne,
					[ScoreTwo] = @NewScoreTwo
			WHERE 	[LocationID] = @OldLocationID
			AND		[TournamentID] = @OldTournamentID
			AND		[TeamOne] = @OldTeamOneID
			AND		[TeamTwo] = @OldTeamTwoID
			AND		[Date] = @OldMatchDate
			AND		[ScoreOne] = @OldScoreOne
			AND		[ScoreTwo] = @OldScoreTwo
			AND		[MatchID] = @MatchID;

		RETURN @@ROWCOUNT;
	END
GO


/*	=======================================================================================
		End of Stored procedures for UPDATING from tables
		Beginning Stored procedures for DELETING for tables
	======================================================================================= */
print '' print '*** DELETING'

print '' print '*** creating procecdure sp_delete_team_by_teamid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_team_by_teamid]
(
    @TeamID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[Team]
        WHERE				[TeamID] = @TeamID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_positiontype_by_positiontypeid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_position_by_positionid]
(
    @PositionTypeID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[PositionType]
        WHERE				[PositionTypeID] = @PositionTypeID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_position_by_positionid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_position_by_positionid]
(
    @PositionID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[Position]
        WHERE				[PositionID] = @PositionID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_player_by_playerid_teamid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_player_by_playerid_teamid]
(
	@PlayerID		[int],
	@TeamID			[int]
)
AS 
    BEGIN 
        DELETE FROM		[dbo].[Player]
        WHERE			[PlayerID] = @PlayerID
		AND				[TeamID] = @TeamID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_tournament_by_tournamentid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_tournament_by_tournamentid]
(
    @TournamentID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[Tournament]
        WHERE				[TournamentID] = @TournamentID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_location_by_locationid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_location_by_locationid]
(
    @LocationID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[Location]
        WHERE				[LocationID] = @LocationID
        RETURN @@ROWCOUNT
    END
GO

print '' print '*** creating procecdure sp_delete_match_by_matchid SP'
GO
CREATE PROCEDURE [dbo].[sp_delete_match_by_matchid]
(
    @MatchID        [int]
)
AS 
    BEGIN 
        DELETE FROM			[dbo].[Match]
        WHERE				[MatchID] = @MatchID
        RETURN @@ROWCOUNT
    END
GO