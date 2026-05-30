
CREATE TABLE Specializari (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Denumire NVARCHAR(100) NOT NULL,
    LocuriBuget INT DEFAULT 0,
    LocuriTaxa INT DEFAULT 0
);


CREATE TABLE Candidati (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nume NVARCHAR(50) NOT NULL,
    Prenume NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100),
    
);


CREATE TABLE Dosare (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdCandidat INT NOT NULL,
    IdSpecializare INT NOT NULL,
    MedieConcurs FLOAT NOT NULL,
    DataInscrierii DATETIME DEFAULT GETDATE(),
    StatusDosar INT DEFAULT 0,

  
    CONSTRAINT FK_Dosar_Candidat FOREIGN KEY (IdCandidat) 
        REFERENCES Candidati(Id) ON DELETE CASCADE,
        
    CONSTRAINT FK_Dosar_Specializare FOREIGN KEY (IdSpecializare) 
        REFERENCES Specializari(Id) ON DELETE CASCADE
);