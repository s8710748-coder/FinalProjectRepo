-- הכנסת דרגות
INSERT INTO Ranks (RankName, MinScore) VALUES 
(N'Rookie', 0),
(N'Explorer', 100),
(N'Pirate', 300),
(N'Conqueror', 450),
(N'Professor',600 ),
(N'Historian', 750),
(N'Emperor', 1000);

-- הכנסת שלבים
--INSERT INTO Levels (LevelNumber, Title, Description) VALUES 
--(1, N'אימפריות מוכרות', N'דגלים מפורסמים מהמאה ה-20'),
--(2, N'מדינות שנעלמו', N'מדינות ואימפריות מהעבר הקרוב');

---- הכנסת מדינות / אימפריות
--INSERT INTO States (StateName, YearsActive, Region, GeneralHistory) VALUES 
--(N'ברית המועצות', N'1922–1991', N'אירופה ואסיה', N'פדרציה סוציאליסטית שהשתרעה על מזרח אירופה וצפון אסיה.'),
--(N'יוגוסלביה', N'1918–1992', N'אירופה', N'מדינה בבלקן שאיחדה עמים דרום-סלאביים.');

---- הכנסת דגלים (בהתאמה ל-Id של States ושל Levels)
--INSERT INTO Flags (FlagTitle, ImagePath, CardInfo, StateId, UnlockLevelId) VALUES 
--(N'דגל ברית המועצות (1955–1980)', N'images/ussr_1955.png', N'פטיש ומגל מוזהבים עם כוכב אדום על רקע אדום.', 1, 1),
--(N'דגל הרפובליקה הפדרלית של יוגוסלביה', N'images/yugoslavia.png', N'טריקולור פאן-סלאבי (כחול-לבן-אדום) עם כוכב אדום במרכז.', 2, 2);