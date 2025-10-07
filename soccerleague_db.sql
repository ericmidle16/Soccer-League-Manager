/* drop the database if it EXISTS */

print '' print '*** dropping database soccerleague_db'
GO
IF EXISTS(SELECT 1 FROM master.dbo.sysdatabases WHERE name = 'soccerleague_db')
BEGIN
	DROP DATABASE [soccerleague_db];
END
GO

print '' print '*** creating database soccerleague_db'
GO
CREATE DATABASE [soccerleague_db];
GO

print '' print '*** using database soccerleague_db'
GO
USE [soccerleague_db];
GO


