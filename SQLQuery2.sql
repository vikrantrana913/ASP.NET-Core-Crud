INSERT INTO Country (CountryName)
VALUES 
('India'),
('United States'),
('Germany');


INSERT INTO State (CountryId, StateName)
VALUES
-- India
(1, 'Uttar Pradesh'),
(1, 'Maharashtra'),
(1, 'Delhi'),

-- United States
(2, 'California'),
(2, 'Texas'),
(2, 'New York'),

-- Germany
(3, 'Bavaria'),
(3, 'Berlin'),
(3, 'Hamburg');


INSERT INTO City (StateId, CityName)
VALUES
-- Uttar Pradesh
(1, 'Lucknow'),
(1, 'Noida'),
(1, 'Kanpur'),

-- Maharashtra
(2, 'Mumbai'),
(2, 'Pune'),
(2, 'Nagpur'),

-- Delhi
(3, 'New Delhi'),
(3, 'Rohini'),
(3, 'Dwarka'),

-- California
(4, 'Los Angeles'),
(4, 'San Francisco'),
(4, 'San Diego'),

-- Texas
(5, 'Houston'),
(5, 'Dallas'),
(5, 'Austin'),

-- New York
(6, 'New York City'),
(6, 'Buffalo'),
(6, 'Albany'),

-- Bavaria
(7, 'Munich'),
(7, 'Nuremberg'),
(7, 'Augsburg'),

-- Berlin
(8, 'Berlin City'),
(8, 'Charlottenburg'),
(8, 'Mitte'),

-- Hamburg
(9, 'Hamburg City'),
(9, 'Altona'),
(9, 'Harburg');


SELECT * FROM Country;
SELECT * FROM State;
SELECT * FROM City;