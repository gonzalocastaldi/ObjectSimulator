-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- master.dbo.ApiKeys definition

-- Drop table

-- DROP TABLE master.dbo.ApiKeys;

CREATE TABLE master.dbo.ApiKeys (
	Id uniqueidentifier NOT NULL,
	CONSTRAINT PK_ApiKeys PRIMARY KEY (Id)
);


-- master.dbo.[__EFMigrationsHistory] definition

-- Drop table

-- DROP TABLE master.dbo.[__EFMigrationsHistory];

CREATE TABLE master.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- master.dbo.Namespaces definition

-- Drop table

-- DROP TABLE master.dbo.Namespaces;

CREATE TABLE master.dbo.Namespaces (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ParentId uniqueidentifier NULL,
	CONSTRAINT PK_Namespaces PRIMARY KEY (Id),
	CONSTRAINT FK_Namespaces_Namespaces_ParentId FOREIGN KEY (ParentId) REFERENCES master.dbo.Namespaces(Id)
);
 CREATE NONCLUSTERED INDEX IX_Namespaces_ParentId ON master.dbo.Namespaces (  ParentId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.Classes definition

-- Drop table

-- DROP TABLE master.dbo.Classes;

CREATE TABLE master.dbo.Classes (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	IsAbstract bit NOT NULL,
	IsSealed bit NOT NULL,
	ParentClassId uniqueidentifier NULL,
	ClassNamespaceId uniqueidentifier NULL,
	CONSTRAINT PK_Classes PRIMARY KEY (Id),
	CONSTRAINT FK_Classes_Classes_ParentClassId FOREIGN KEY (ParentClassId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Classes_Namespaces_ClassNamespaceId FOREIGN KEY (ClassNamespaceId) REFERENCES master.dbo.Namespaces(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Classes_ClassNamespaceId ON master.dbo.Classes (  ClassNamespaceId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Classes_ParentClassId ON master.dbo.Classes (  ParentClassId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.Interfaces definition

-- Drop table

-- DROP TABLE master.dbo.Interfaces;

CREATE TABLE master.dbo.Interfaces (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	InterfaceNamespaceId uniqueidentifier NULL,
	ClassId uniqueidentifier NULL,
	CONSTRAINT PK_Interfaces PRIMARY KEY (Id),
	CONSTRAINT FK_Interfaces_Classes_ClassId FOREIGN KEY (ClassId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Interfaces_Namespaces_InterfaceNamespaceId FOREIGN KEY (InterfaceNamespaceId) REFERENCES master.dbo.Namespaces(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Interfaces_ClassId ON master.dbo.Interfaces (  ClassId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Interfaces_InterfaceNamespaceId ON master.dbo.Interfaces (  InterfaceNamespaceId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.Methods definition

-- Drop table

-- DROP TABLE master.dbo.Methods;

CREATE TABLE master.dbo.Methods (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	ReturnType nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	IsAbstract bit NOT NULL,
	IsSealed bit NOT NULL,
	AccessModifier int NOT NULL,
	ClassId uniqueidentifier NULL,
	InvokedMethodsString nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT N'' NOT NULL,
	IsOverride bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	IsStatic bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	IsVirtual bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	InterfaceId uniqueidentifier NULL,
	CONSTRAINT PK_Methods PRIMARY KEY (Id),
	CONSTRAINT FK_Methods_Classes_ClassId FOREIGN KEY (ClassId) REFERENCES master.dbo.Classes(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Methods_Interfaces_InterfaceId FOREIGN KEY (InterfaceId) REFERENCES master.dbo.Interfaces(Id)
);
 CREATE NONCLUSTERED INDEX IX_Methods_ClassId ON master.dbo.Methods (  ClassId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.Parameters definition

-- Drop table

-- DROP TABLE master.dbo.Parameters;

CREATE TABLE master.dbo.Parameters (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TypeId uniqueidentifier NULL,
	MethodId uniqueidentifier NULL,
	InstanceId uniqueidentifier NULL,
	CONSTRAINT PK_Parameters PRIMARY KEY (Id),
	CONSTRAINT FK_Parameters_Classes_InstanceId FOREIGN KEY (InstanceId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Parameters_Classes_TypeId FOREIGN KEY (TypeId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Parameters_Methods_MethodId FOREIGN KEY (MethodId) REFERENCES master.dbo.Methods(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Parameters_InstanceId ON master.dbo.Parameters (  InstanceId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Parameters_MethodId ON master.dbo.Parameters (  MethodId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Parameters_TypeId ON master.dbo.Parameters (  TypeId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.Variables definition

-- Drop table

-- DROP TABLE master.dbo.Variables;

CREATE TABLE master.dbo.Variables (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TypeId uniqueidentifier NULL,
	MethodId uniqueidentifier NULL,
	InstanceId uniqueidentifier NULL,
	CONSTRAINT PK_Variables PRIMARY KEY (Id),
	CONSTRAINT FK_Variables_Classes_InstanceId FOREIGN KEY (InstanceId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Variables_Classes_TypeId FOREIGN KEY (TypeId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Variables_Methods_MethodId FOREIGN KEY (MethodId) REFERENCES master.dbo.Methods(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Variables_InstanceId ON master.dbo.Variables (  InstanceId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Variables_MethodId ON master.dbo.Variables (  MethodId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Variables_TypeId ON master.dbo.Variables (  TypeId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.[Attributes] definition

-- Drop table

-- DROP TABLE master.dbo.[Attributes];

CREATE TABLE master.dbo.[Attributes] (
	Id uniqueidentifier NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TypeId uniqueidentifier NULL,
	AccessModifier int NOT NULL,
	ClassId uniqueidentifier NULL,
	IsStatic bit DEFAULT CONVERT([bit],(0)) NOT NULL,
	InstanceId uniqueidentifier NULL,
	CONSTRAINT PK_Attributes PRIMARY KEY (Id),
	CONSTRAINT FK_Attributes_Classes_ClassId FOREIGN KEY (ClassId) REFERENCES master.dbo.Classes(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Attributes_Classes_InstanceId FOREIGN KEY (InstanceId) REFERENCES master.dbo.Classes(Id),
	CONSTRAINT FK_Attributes_Classes_TypeId FOREIGN KEY (TypeId) REFERENCES master.dbo.Classes(Id)
);
 CREATE NONCLUSTERED INDEX IX_Attributes_ClassId ON master.dbo.Attributes (  ClassId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Attributes_InstanceId ON master.dbo.Attributes (  InstanceId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Attributes_TypeId ON master.dbo.Attributes (  TypeId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- master.dbo.MethodInvocation definition

-- Drop table

-- DROP TABLE master.dbo.MethodInvocation;

CREATE TABLE master.dbo.MethodInvocation (
	InvokedMethodId uniqueidentifier NOT NULL,
	InvokerMethodId uniqueidentifier NOT NULL,
	CONSTRAINT PK_MethodInvocation PRIMARY KEY (InvokedMethodId,InvokerMethodId),
	CONSTRAINT FK_MethodInvocation_Methods_InvokedMethodId FOREIGN KEY (InvokedMethodId) REFERENCES master.dbo.Methods(Id) ON DELETE CASCADE,
	CONSTRAINT FK_MethodInvocation_Methods_InvokerMethodId FOREIGN KEY (InvokerMethodId) REFERENCES master.dbo.Methods(Id)
);
 CREATE NONCLUSTERED INDEX IX_MethodInvocation_InvokerMethodId ON master.dbo.MethodInvocation (  InvokerMethodId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- dbo.spt_values source

CREATE OR ALTER view spt_values as
select name collate database_default as name,
	number,
	type collate database_default as type,
	low, high, status
from sys.spt_values;