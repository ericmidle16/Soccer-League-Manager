print '' print '*** using database soccerleague_db'
GO
USE [soccerleague_db];
GO

print '' print '*** inserting User test RECORDS'
GO
INSERT INTO [dbo].[User]
		([GivenName], [FamilyName], [DOB], [Email])
	VALUES
		('System', 'Admin', '2000-01-01', 'admin@root.user'),
		('Eric', 'Idle', '1999-04-16','ei@company.com'),
		('Jacob', 'Eisenberg', '2005-07-15','je@company.com'),
		('Ellie', 'Eisenberg', '2008-10-31','ee@company.com'),
		('Reube', 'Allnatt', '1988-08-27', 'rallnatt0@salon.com'),
		('Rick', 'Spidle', '1990-04-16','rs@company.com'),
		('Jinny', 'Felmingham', '1984-11-29', 'jfelmingham2@europa.eu'),
		('Carree', 'Siss', '1998-01-20', 'csiss3@yolasite.com'),
		('Peri', 'Breckwell', '1980-11-04', 'pbreckwell4@bloomberg.com'),
		('Sonia', 'Ateggart', '1997-02-02', 'sateggart5@accuweather.com'),
		('Harley', 'Widdecombe', '1984-01-22', 'hwiddecombe6@hud.gov'),
		('Katha', 'Elland', '1980-08-21', 'kelland7@etsy.com'),
		('Melesa', 'Suffe', '1981-09-19', 'msuffe8@homestead.com'),
		('Meryl', 'Stanman', '2003-06-15', 'mstanman9@studiopress.com'),
		('Obadiah', 'Guerre', '1982-12-18', 'oguerrea@free.fr'),
		('Shanta', 'Cadd', '1994-02-19', 'scaddb@so-net.ne.jp')
GO

print '' print '*** inserting Roles test RECORDS'
GO
INSERT INTO [dbo].[Role]
		([RoleID], [Description])
	VALUES
		('Admin', 'Manages users and user accounts.'),
		('User', 'Can use the software.')
GO

print '' print '*** inserting UserRole test RECORDS'
GO
INSERT INTO [dbo].[UserRole]
		([RoleID], [UserID])
	VALUES
		('Admin', 1000000),
		('User', 1000001),
		('User', 1000002),
		('User', 1000003),
		('User', 1000004),
		('User', 1000005),
		('User', 1000006),
		('User', 1000007),
		('User', 1000008),
		('User', 1000009),
		('User', 1000010),
		('User', 1000011),
		('User', 1000012),
		('User', 1000013),
		('User', 1000014),
		('User', 1000015)

GO

print '' print '*** inserting Team test RECORDS'
GO
INSERT INTO [dbo].[Team]
		([UserID], [Name], [City], [State], [Country])
	VALUES
		(1000001, 'Eagles FC', 'Philadelphia', 'Pennsylvania', 'USA'),
		(1000002, 'Twain Tigers', 'Iowa City', 'Iowa', 'USA'),
		(1000003, 'Herbert Hillbillies', 'Lexington', 'Kentucky', 'USA'),
		(1000004, 'Cave Dwellers Sports', 'Unknown Basement', 'Washington', 'USA'),
		(1000005, 'Fedora Eaters', 'Omaha', 'Nebraska', 'USA'),
		(1000001, 'Lions United', 'Chicago', 'Illinois', 'USA'),
		(1000002, 'Redhawks SC', 'Houston', 'Texas', 'USA'),
		(1000003, 'Sharks FC', 'San Diego', 'California', 'USA'),
		(1000004, 'Titans SC', 'Phoenix', 'Arizona', 'USA'),
		(1000005, 'Wolves United', 'Denver', 'Colorado', 'USA'),
		(1000006, 'Falcons FC', 'Miami', 'Florida', 'USA'),
		(1000007, 'Storm SC', 'Seattle', 'Washington', 'USA'),
		(1000008, 'Grizzlies FC', 'Nashville', 'Tennessee', 'USA'),
		(1000009, 'Cyclones SC', 'Des Moines', 'Iowa', 'USA'),
		(1000010, 'Rangers United', 'Dallas', 'Texas', 'USA'),
		(1000011, 'Panthers FC', 'Charlotte', 'North Carolina', 'USA'),
		(1000012, 'Comets SC', 'Cleveland', 'Ohio', 'USA'),
		(1000013, 'Thunder FC', 'Atlanta', 'Georgia', 'USA'),
		(1000014, 'Blizzards SC', 'Minneapolis', 'Minnesota', 'USA')
GO

print '' print '*** inserting PositionType test RECORDS'
GO
INSERT INTO [dbo].[PositionType]
		([PositionTypeID], [Description])
	VALUES
		('Offensive', 'Attack oriented position.'),
		('Defensive', 'Defend oriented position.'),
		('N/A', 'Not applicable to player position.')
GO

print '' print '*** inserting Position test RECORDS'
GO
INSERT INTO [dbo].[Position]
		([PositionID], [Description])
	VALUES
		('Goalie','Defends the goal and prevents the opposing team from scoring.'),
        ('Left Back','Defensive player on the left side who helps prevent attacks and supports wing play.'),
        ('Right Back','Defensive player on the right side who stops opposition wingers and supports forward plays.'),
        ('Center Back','Central defender responsible for stopping strikers and organizing the back line.'),
        ('Left Midfielder','Operates on the left side of midfield; supports both defense and attack.'),
        ('Right Midfielder','Plays on the right flank of the midfield; contributes to both offensive and defensive actions.'),
        ('Center Midfielder','Central player who links defense and attack, often controlling the game tempo.'),
        ('Left Wing','Attacking player who operates on the left wing to deliver crosses and create chances.'),
        ('Right Wing','Forward player on the right flank who provides width, pace, and crosses into the box.'),
        ('Striker','Primary forward player whose main role is to score goals.')
GO

print '' print '*** inserting Player test RECORDS'
GO
INSERT INTO [dbo].[Player]
		([TeamID], [PositionID], [PositionTypeID], [GivenName], [FamilyName], [Age], [JerseyNumber])
	VALUES
		(1000000, 'Goalie', 'N/A', 'Jeff', 'Jiffy', 26, '56'),
		(1000000, 'Left Back', 'Defensive','Steph', 'Stiffy', 34, '34'),
		(1000000, 'Right Back', 'Defensive','Saif', 'Suffy', 28, '55'),
		(1000001, 'Goalie', 'N/A', 'Keff', 'Kiffy', 26, '56'),
		(1000001, 'Left Back', 'Defensive', 'Leph', 'Liffy', 34, '34'),
		(1000001, 'Right Back', 'Defensive', 'Daif', 'Duffy', 28, '55'),
		(1000000, 'Center Back', 'Defensive', 'Mike', 'Miffy', 30, '21'),
		(1000000, 'Left Wing', 'Offensive', 'Tony', 'Toffy', 25, '11'),
		(1000000, 'Striker', 'Offensive', 'Rick', 'Ruffy', 29, '9'),
		(1000000, 'Center Midfielder', 'Defensive', 'Chris', 'Chiffy', 27, '8'),
		(1000000, 'Right Wing', 'Offensive', 'Nate', 'Niffy', 24, '17'),
		(1000001, 'Center Back', 'Defensive', 'Jake', 'Juffy', 31, '22'),
		(1000001, 'Left Wing', 'Offensive', 'Liam', 'Laffy', 23, '12'),
		(1000001, 'Striker', 'Offensive', 'Drew', 'Daffy', 28, '10'),
		(1000001, 'Center Midfielder', 'Offensive', 'Evan', 'Effy', 26, '7'),
		(1000001, 'Right Wing', 'Offensive', 'Zane', 'Ziffy', 25, '18'),
		(1000002, 'Goalie', 'N/A', 'Brian', 'Biffy', 27, '99'),
		(1000002, 'Left Back', 'Defensive', 'Charlie', 'Chiffy', 32, '5'),
		(1000002, 'Right Back', 'Defensive', 'Sam', 'Sammie', 29, '3'),
		(1000002, 'Center Back', 'Defensive', 'Oscar', 'Ozzie', 31, '4'),
		(1000002, 'Left Midfielder', 'Defensive', 'Aaron', 'Affy', 28, '6'),
		(1000002, 'Right Midfielder', 'Defensive', 'Gabe', 'Giffy', 26, '7'),
		(1000002, 'Center Midfielder', 'Defensive', 'Victor', 'Viffy', 30, '8'),
		(1000002, 'Left Wing', 'Offensive', 'Max', 'Manny', 23, '11'),
		(1000002, 'Right Wing', 'Offensive', 'Ian', 'Iffy', 24, '13'),
		(1000002, 'Striker', 'Offensive', 'Luke', 'Lenny', 29, '9'),
		(1000003, 'Goalie', 'N/A', 'Noah', 'Nuffy', 26, '55'),
		(1000003, 'Left Back', 'Defensive', 'Ethan', 'Effy', 33, '4'),
		(1000003, 'Right Back', 'Defensive', 'Caleb', 'Cally', 27, '2'),
		(1000003, 'Center Back', 'Defensive', 'Liam', 'Lilly', 30, '23'),
		(1000003, 'Left Midfielder', 'Defensive', 'Nathan', 'Nanny', 32, '6'),
		(1000003, 'Right Midfielder', 'Defensive', 'James', 'Jamy', 25, '8'),
		(1000003, 'Center Midfielder', 'Defensive', 'David', 'Davy', 28, '7'),
		(1000003, 'Left Wing', 'Offensive', 'Zach', 'Zaddy', 24, '10'),
		(1000003, 'Right Wing', 'Offensive', 'Ryan', 'Riffy', 26, '12'),
		(1000003, 'Striker', 'Offensive', 'Evan', 'Ezzie', 29, '15'),
		(1000004, 'Goalie', 'N/A', 'Dylan', 'Duffy', 28, '99'),
		(1000004, 'Left Back', 'Defensive', 'Jake', 'Jiffy', 31, '6'),
		(1000004, 'Right Back', 'Defensive', 'Luca', 'Luffy', 27, '5'),
		(1000004, 'Center Back', 'Defensive', 'Aidan', 'Affy', 29, '4'),
		(1000004, 'Left Midfielder', 'Defensive', 'Oscar', 'Ozzie', 30, '7'),
		(1000004, 'Right Midfielder', 'Defensive', 'Mark', 'Marty', 26, '3'),
		(1000004, 'Center Midfielder', 'Defensive', 'Theo', 'Thompson', 32, '8'),
		(1000004, 'Left Wing', 'Offensive', 'Jonah', 'Jams', 23, '11'),
		(1000004, 'Right Wing', 'Offensive', 'Chris', 'Carty', 25, '13'),
		(1000004, 'Striker', 'Offensive', 'Ben', 'Benny', 28, '9'),
		(1000005, 'Goalie', 'N/A', 'Eli', 'Effy', 27, '1'),
		(1000005, 'Left Back', 'Defensive', 'Daniel', 'Dandy', 30, '4'),
		(1000005, 'Right Back', 'Defensive', 'Nico', 'Neymar', 26, '2'),
		(1000005, 'Center Back', 'Defensive', 'Cole', 'Coby', 32, '22'),
		(1000005, 'Left Midfielder', 'Defensive', 'Ryan', 'Riley', 28, '6'),
		(1000005, 'Right Midfielder', 'Defensive', 'Finn', 'Fenny', 27, '10'),
		(1000005, 'Center Midfielder', 'Defensive', 'Charlie', 'Chaz', 31, '7'),
		(1000005, 'Left Wing', 'Offensive', 'Gavin', 'Gilly', 23, '11'),
		(1000005, 'Right Wing', 'Offensive', 'Zane', 'Zeddie', 24, '14'),
		(1000005, 'Striker', 'Offensive', 'Hunter', 'Hughes', 29, '9'),
		(1000006, 'Goalie', 'N/A', 'Jack', 'Jenkins', 29, '99'),
		(1000006, 'Left Back', 'Defensive', 'Liam', 'Lomas', 30, '6'),
		(1000006, 'Right Back', 'Defensive', 'Ethan', 'Evans', 28, '5'),
		(1000006, 'Center Back', 'Defensive', 'Daniel', 'Daniels', 32, '4'),
		(1000006, 'Left Midfielder', 'Defensive', 'Kevin', 'Kendrick', 27, '7'),
		(1000006, 'Right Midfielder', 'Defensive', 'Mason', 'Mills', 26, '3'),
		(1000006, 'Center Midfielder', 'Defensive', 'David', 'Dunn', 31, '8'),
		(1000006, 'Left Wing', 'Offensive', 'Seth', 'Smith', 23, '11'),
		(1000006, 'Right Wing', 'Offensive', 'Oscar', 'Olson', 25, '13'),
		(1000006, 'Striker', 'Offensive', 'Lucas', 'Lyle', 28, '9'),
		(1000007, 'Goalie', 'N/A', 'Adam', 'Anderson', 26, '1'),
		(1000007, 'Left Back', 'Defensive', 'James', 'Johnson', 30, '4'),
		(1000007, 'Right Back', 'Defensive', 'Tyler', 'Thompson', 27, '2'),
		(1000007, 'Center Back', 'Defensive', 'Brian', 'Bennett', 33, '22'),
		(1000007, 'Left Midfielder', 'Defensive', 'Nick', 'Nelson', 28, '6'),
		(1000007, 'Right Midfielder', 'Defensive', 'Zach', 'Ziegler', 25, '10'),
		(1000007, 'Center Midfielder', 'Defensive', 'Jacob', 'Jones', 31, '7'),
		(1000007, 'Left Wing', 'Offensive', 'Evan', 'Edwards', 23, '11'),
		(1000007, 'Right Wing', 'Offensive', 'Connor', 'Cameron', 24, '14'),
		(1000007, 'Striker', 'Offensive', 'Ryan', 'Roberts', 29, '9');
GO

print '' print '*** inserting Contract test RECORDS'
GO
INSERT INTO [dbo].[Contract]
		([PlayerID], [TeamID], [Salary], [StartDate], [EndDate])
	VALUES
		(1000000, 1000001, 0.00, '2024-02-12', '2026-01-01'),
		(1000001, 1000001, 1.99, '2024-12-12', '2026-01-01'),
		(1000002, 1000001, 19990.49, '2024-05-09', '2029-01-01')
GO

print '' print '*** inserting Tournament test RECORDS'
GO
INSERT INTO [dbo].[Tournament]
		([Name], [Description])
	VALUES
		('Special', 'You know why.'),
		('Dirty Duty Cup', 'More the duty, more the dirty!'),
		('Jeffery and his backyard', 'Is this place passing regulations?'),
		('Goaling Goobers Cup', 'Pure fun for the whole team and family.'),
		('Regular Match', 'Typical match, non-tournment match.'),
		('Ultimate Showdown', 'Where the best teams come to prove themselves!'),
		('Backyard Battle', 'Casual yet competitive fun, straight from the backyard!'),
		('Champions League', 'Only the best of the best, fighting for the crown.'),
		('Midnight Madness', 'The tournament that never sleeps—under the stars!'),
		('Rookie Rumble', 'For the newcomers, where fresh talent shines!')
GO

print '' print '*** inserting Location test RECORDS'
GO
INSERT INTO [dbo].[Location]
		([Name], [City], [State], [Country], [Description])
	VALUES
		('YMCA', 'Coralville', 'Iowa', 'USA', 'They are still around?'),
		('U of I Fields', 'Coralville', 'Iowa', 'USA', 'University of Iowa outdoor soccer fields.'),
		('U of I Gym', 'Iowa City', 'Iowa', 'USA', 'University of Iowa indoor soccer courts.'),
		('St. Peter Fields', 'Tuma', 'Iowa', 'USA', 'Worst place to play soccer.'),
		('Redwood Park', 'San Francisco', 'California', 'USA', 'Beautiful park for soccer and outdoor activities.'),
		('Central Park', 'New York', 'New York', 'USA', 'Famous park in the heart of Manhattan with plenty of space for sports.'),
		('LA Galaxy Stadium', 'Los Angeles', 'California', 'USA', 'Home stadium of LA Galaxy, known for its high-end facilities.'),
		('Nike Headquarters Field', 'Beaverton', 'Oregon', 'USA', 'Private field used for professional training sessions.'),
		('Chicago Soccer Complex', 'Chicago', 'Illinois', 'USA', 'Large indoor facility with multiple soccer fields.'),
		('Miami Sports Complex', 'Miami', 'Florida', 'USA', 'State-of-the-art soccer complex located in the heart of Miami.'),
		('BBVA Compass Stadium', 'Houston', 'Texas', 'USA', 'Home stadium of the Houston Dynamo with a great atmosphere.'),
		('Chase Field', 'Phoenix', 'Arizona', 'USA', 'Baseball stadium that occasionally hosts soccer events.'),
		('Orlando City Soccer Stadium', 'Orlando', 'Florida', 'USA', 'A world-class soccer stadium in central Florida.'),
		('Lumen Field', 'Seattle', 'Washington', 'USA', 'Home of the Seattle Sounders FC, offering incredible fan engagement.'),
		('Georgetown University Field', 'Washington D.C.', 'District of Columbia', 'USA', 'University field used for collegiate soccer games.'),
		('Ballpark Village', 'St. Louis', 'Missouri', 'USA', 'Entertainment district with soccer fields and activities for all ages.'),
		('Hersheypark Stadium', 'Hershey', 'Pennsylvania', 'USA', 'Sports complex located near Hershey, PA with great facilities.'),
		('Mount Hood Soccer Complex', 'Portland', 'Oregon', 'USA', 'Outdoor soccer complex with breathtaking views of Mount Hood.'),
		('Ford Field', 'Detroit', 'Michigan', 'USA', 'Multi-purpose stadium hosting both football and soccer events.'),
		('U.S. Bank Stadium', 'Minneapolis', 'Minnesota', 'USA', 'Indoor stadium used for major sporting events including soccer.'),
		('Wrigley Field', 'Chicago', 'Illinois', 'USA', 'Famous baseball field that occasionally hosts soccer games.'),
		('Zions Bank Stadium', 'Sandy', 'Utah', 'USA', 'Home stadium for Real Salt Lake and great venue for soccer matches.'),
		('Bank of California Stadium', 'Los Angeles', 'California', 'USA', 'Home stadium of LAFC, known for its fan experience and atmosphere.'),
		('Highmark Stadium', 'Pittsburgh', 'Pennsylvania', 'USA', 'Stadium located along the river with scenic views and great games.');
GO

print '' print '*** inserting Match test RECORDS'
GO
INSERT INTO [dbo].[Match]
		([LocationID], [TournamentID], [TeamOne], [TeamTwo], [Date], [ScoreOne], [ScoreTwo])
	VALUES
			(1000000, 1000004, 1000000, 1000001, '2025-05-13','' ,''),
			(1000001, 1000004, 1000000, 1000001, '2025-05-20','' ,'')
GO
