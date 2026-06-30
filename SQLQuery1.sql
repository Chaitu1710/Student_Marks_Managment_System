USE STUDENTMARKSMANAGMENTSYSTEMDB;


CREATE TABLE Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,

    RollNo VARCHAR(20) NOT NULL,

    Name VARCHAR(100) NOT NULL,

    Email VARCHAR(100),

    Department VARCHAR(50),

    Semester INT
);



CREATE TABLE Marks
(
    MarkId INT IDENTITY(1,1) PRIMARY KEY,

    StudentId INT,

    MidSem INT,

    FinalExam INT,

    Assignment INT,

    Practical INT,

    FOREIGN KEY(StudentId)
    REFERENCES Students(StudentId)
);