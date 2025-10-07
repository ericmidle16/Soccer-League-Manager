echo off

rem batch file to run a sql script with sqlexpress

sqlcmd -S localhost -E -i soccerleague_db.sql
sqlcmd -S localhost -E -i soccer_tables.sql
sqlcmd -S localhost -E -i soccer_data.sql
sqlcmd -S localhost -E -i soccer_sp.sql

rem sqlcmd -S 127.0.0.1 -E -i %1	different version of above, %1 select any db, 127 is for localhost

echo .
echo if no error messages appear, the DB was created (but check)
pause