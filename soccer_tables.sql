print '' print '*** using database soccerleague_db'
GO
USE [soccerleague_db];
GO

print '' print '*** creating User table ***'
GO
CREATE TABLE [dbo].[User] (
	[UserID]			[int] IDENTITY(1000000, 1)	NOT NULL,
	[GivenName]			[nvarchar](255)				NOT NULL,
	[FamilyName]		[nvarchar](255)				NOT NULL,
	[DOB]				[DATE]						NOT NULL,
	[Email]				[nvarchar](255)				NOT NULL,
	[PasswordHash]		[nvarchar](100)				NOT NULL DEFAULT
		'9c9064c59f1ffa2e174ee754d2979be80dd30db552ec03e7e327e9b1a4bd594e',
	[Active]			[bit]						NOT NULL DEFAULT 1,
	
	CONSTRAINT [pk_userid] PRIMARY KEY([UserID] ASC),
	CONSTRAINT [ak_email] UNIQUE([Email] ASC)

)
GO

print '' print '*** creating Role table ***'
GO
CREATE TABLE [dbo].[Role] (
	[RoleID]			[nvarchar](255)			NOT NULL,
	[Description]		[nvarchar](255)			NULL,
	
	CONSTRAINT [pk_roleid] PRIMARY KEY ([RoleID] ASC)
)
GO

print '' print '*** creating UserRole table ***'
GO
CREATE TABLE [dbo].[UserRole] (
	[UserID]			[int]					NOT NULL,
	[RoleID]			[nvarchar](255)			NOT NULL,
	
	CONSTRAINT [pk_user_role_id] PRIMARY KEY ([UserID], [RoleID]),
	CONSTRAINT [fk_user_role_userid] FOREIGN KEY ([UserID])
		REFERENCES [User]([UserID]),
	CONSTRAINT [fk_user_role_roleid] FOREIGN KEY ([RoleID])
		REFERENCES [Role]([RoleID])
)
GO

print '' print '*** creating Team table ***'
GO
CREATE TABLE [dbo].[Team] (
	[TeamID]		[int] IDENTITY(1000000, 1)	NOT NULL,
	[UserID]		[int]						NOT NULL,
	[Name]			[nvarchar](255)				NOT NULL,
	[City]			[nvarchar](255)				NOT NULL,
	[State]			[nvarchar](255)				NULL DEFAULT 'Unavailable',
	[Country]		[nvarchar](255)				NOT NULL,
	[Active]		[bit]						NOT NULL DEFAULT 1
	
	CONSTRAINT [pk_teamid] PRIMARY KEY([TeamID] ASC),
	CONSTRAINT [fk_user_team_userid] FOREIGN KEY ([UserID])
		REFERENCES [User]([UserID])
)
GO

print '' print '*** creating PositionType table ***'
GO
CREATE TABLE [dbo].[PositionType] (
	[PositionTypeID]		[nvarchar](255)				NOT NULL,
	[Description]			[nvarchar](255)				NULL DEFAULT 'To be evaluated'
	
	CONSTRAINT [pk_pos_type] PRIMARY KEY([PositionTypeID] ASC)
)
GO

print '' print '*** creating Position table ***'
GO
CREATE TABLE [dbo].[Position] (
	[PositionID]		[nvarchar](255)					NOT NULL,
	[Description]		[nvarchar](255)					NULL DEFAULT 'To be evaluated'
	
	CONSTRAINT [pk_posid] PRIMARY KEY([PositionID] ASC)
)
GO

print '' print '*** creating Player table ***'
GO
CREATE TABLE [dbo].[Player] (
	[PlayerID]			[int] IDENTITY(1000000, 1)	NOT NULL,
	[TeamID]			[int]						NOT NULL,
	[PositionID]		[nvarchar](255)				NOT NULL,
	[PositionTypeID]	[nvarchar](255)				NOT NULL,
	[GivenName]			[nvarchar](255)				NOT NULL,
	[FamilyName]		[nvarchar](255)				NOT NULL,
	[Age]				[int]						NOT NULL,
	[JerseyNumber]		[nvarchar](3)				NULL DEFAULT 'Unassigned',
	[Active]			[bit]						NOT NULL DEFAULT 1,
	
	CONSTRAINT [pk_playerid] PRIMARY KEY([PlayerID] ASC),
	CONSTRAINT [fk_team_player_teamid] FOREIGN KEY ([TeamID])
		REFERENCES [Team]([TeamID]),
	CONSTRAINT [fk_position_player_positionid] FOREIGN KEY ([PositionID])
		REFERENCES [Position]([PositionID]),
	CONSTRAINT [fk_positiontype_player_positiontypeid] FOREIGN KEY ([PositionTypeID])
		REFERENCES [PositionType]([PositionTypeID])
)
GO

print '' print '*** creating Contract table ***'
GO
CREATE TABLE [dbo].[Contract] (
	[ContractID]		[int] IDENTITY(1000000, 1)	NOT NULL,
	[PlayerID]			[int]						NOT NULL,
	[TeamID]			[int]						NOT NULL,
	[Salary]			[decimal](9,2)				NOT NULL,
	[StartDate]			[DATE]						NOT NULL,
	[EndDate]			[DATE]						NOT NULL,
	[Active]			[bit]						NOT NULL DEFAULT 1,
	
	CONSTRAINT [pk_contractid] PRIMARY KEY([ContractID] ASC),
	CONSTRAINT [fk_player_contract_playerid] FOREIGN KEY ([PlayerID])
		REFERENCES [Player]([PlayerID])
		ON DELETE CASCADE,
	CONSTRAINT [fk_team_contract_teamid] FOREIGN KEY ([TeamID])
		REFERENCES [Team]([TeamID])
)
GO

print '' print '*** creating Tournament table ***'
GO
CREATE TABLE [dbo].[Tournament] (
	[TournamentID]		[int] IDENTITY(1000000, 1)	NOT NULL,
	[Name]				[nvarchar](255)				NOT NULL,
	[Description]		[nvarchar](255)				NOT NULL,
	[Active]			[bit]						NOT NULL DEFAULT 1

	CONSTRAINT [pk_tournament] PRIMARY KEY([TournamentID] ASC)
)
GO

print '' print '*** creating Location table ***'
GO
CREATE TABLE [dbo].[Location] (
	[LocationID]		[int] IDENTITY(1000000, 1)	NOT NULL,
	[Name]				[nvarchar](255)				NOT NULL,
	[City]				[nvarchar](255)				NOT NULL,
	[State]				[nvarchar](255)				NOT NULL,
	[Country]			[nvarchar](255)				NOT NULL,
	[Description]		[nvarchar](255)				NOT NULL,
	[Active]			[bit]						NOT NULL DEFAULT 1

	CONSTRAINT [pk_location] PRIMARY KEY([LocationID] ASC)
)
GO

print '' print '*** creating Match table ***'
GO
CREATE TABLE [dbo].[Match] (
	[MatchID]			[int] IDENTITY(1000000, 1)	NOT NULL,
	[LocationID]		[int]						NOT NULL,
	[TournamentID]		[int]						NOT NULL,
	[TeamOne]			[int]						NOT NULL,
	[TeamTwo]			[int]						NOT NULL,
	[Date]				[DATE]						NOT NULL,
	[ScoreOne]			[int]						NULL DEFAULT 0,
	[ScoreTwo]			[int]						NULL DEFAULT 0

	CONSTRAINT [pk_matchid] PRIMARY KEY([MatchID] ASC),
	CONSTRAINT [fk_match_location] FOREIGN KEY ([LocationID])
		REFERENCES [Location]([LocationID]),
	CONSTRAINT [fk_match_tournament] FOREIGN KEY ([TournamentID])
		REFERENCES [Tournament]([TournamentID]),
	CONSTRAINT [fk_match_team_one] FOREIGN KEY ([TeamOne])
		REFERENCES [Team]([TeamID]),
	CONSTRAINT [fk_match_team_two] FOREIGN KEY ([TeamTwo])
		REFERENCES [Team]([TeamID])
)
GO
