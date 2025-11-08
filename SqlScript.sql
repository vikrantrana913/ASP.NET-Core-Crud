Create database Lallatop

use Lallatop

CREATE TABLE Country (
    CountryId INT IDENTITY PRIMARY KEY,
    CountryName VARCHAR(100)
);

CREATE TABLE State (
    StateId INT IDENTITY PRIMARY KEY,
    CountryId INT FOREIGN KEY REFERENCES Country(CountryId),
    StateName VARCHAR(100)
);


CREATE TABLE City (
    CityId INT IDENTITY PRIMARY KEY,
    StateId INT FOREIGN KEY REFERENCES State(StateId),
    CityName VARCHAR(100)
);

CREATE TABLE Candidate (
    CandidateId INT IDENTITY PRIMARY KEY,
    FullName VARCHAR(100),
    ContactNumber VARCHAR(15),
    Email VARCHAR(100),
    CountryId INT FOREIGN KEY REFERENCES Country(CountryId),
    StateId INT FOREIGN KEY REFERENCES State(StateId),
    CityId INT FOREIGN KEY REFERENCES City(CityId),
    Dob DATE,
    Gender VARCHAR(10),
    Python bit,
    Java bit,
    Photo NVARCHAR(Max),
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);

Create procedure sp_InsertCandidate
(
    @FullName VARCHAR(100),
    @ContactNumber VARCHAR(15),
    @Email VARCHAR(100),
    @CountryId INT,
    @StateId INT,
    @CityId INT,
    @Dob DATE,
    @Gender VARCHAR(10),
    @Python bit,
    @Java bit,
    @Photo NVARCHAR(200)
)
As
begin
Insert into Candidate (FullName,ContactNumber,Email,CountryId,StateId,CityId,Dob,Gender,Python,Java,Photo)
values(@FullName,@ContactNumber,@Email,@CountryId,@StateId,@CityId,@Dob,@Gender,@Python,@Java,@Photo)
end

Create procedure GetAllCandidate
as
begin
select 
c.CandidateId,c.FullName,c.ContactNumber,c.Email,co.CountryName,s.StateName,ci.CityName,c.Dob,c.Gender,c.Python,c.Java,c.Photo
from Candidate c inner join Country co on c.CountryId=co.CountryId
inner join State s on c.StateId=s.StateId
inner join City ci on c.CityId=ci.CityId;
end

use lallatop

Create Procedure DeleteCandidateData
(
@CandidateId int
)
As
begin
Delete from Candidate where CandidateId=@CandidateId
end

Create procedure UpdateCandidate
(
@CandidateId int,
@FullName varchar(100),
@ContactNumber varchar(15),
@Email varchar(100),
@CountryId int,
@StateId int,
@CityId int,
@Dob date,
@Gender varchar(10),
@Python bit,
@Java bit,
@Photo nvarchar(max)=null
)
as
begin
if @Photo IS NOT Null
begin
Update Candidate Set FullName=@FullName,ContactNumber=@ContactNumber,Email=@Email,CountryId=@CountryId,StateId=@StateId,CityId=@CityId,Dob=@Dob,Gender=@Gender,Python=@Python,Java=@Java,Photo=@Photo,ModifiedDate=GetDate() where CandidateId=@CandidateId;
end
else
begin
Update Candidate Set FullName=@FullName,ContactNumber=@ContactNumber,Email=@Email,CountryId=@CountryId,StateId=@StateId,CityId=@CityId,Dob=@Dob,Gender=@Gender,Python=@Python,Java=@Java,ModifiedDate=GetDate() where CandidateId=@CandidateId;
end
end

Create procedure GetCandidateById
(
@CandidateId int
)
as
begin
select 
c.CandidateId,c.FullName,c.ContactNumber,c.Email,co.CountryName,s.StateName,ci.CityName,c.Dob,c.Gender,c.Python,c.Java,c.Photo
,co.CountryId,s.StateId,ci.CityId from Candidate c inner join Country co on c.CountryId=co.CountryId
inner join State s on c.StateId=s.StateId
inner join City ci on c.CityId=ci.CityId where CandidateId=@CandidateId;
end
use Lallatop


Create Procedure GetState
(
@CountryId int 
)
as
begin
Select * from State where CountryId=@CountryId
end

Create procedure GetCity
(
@StateId int
)
as
begin
select * from City where StateId=@StateId
end

Exec GetCountry
Exec GetState 2
Exec GetCity 2

select * from Candidate