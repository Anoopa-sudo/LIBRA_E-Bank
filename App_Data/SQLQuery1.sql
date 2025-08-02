SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[AccountType](
	[AccountTypeId] [int] IDENTITY(1,1) NOT NULL,
	[AccountTypeName] [varchar](100) NULL,
 CONSTRAINT [PK_AccountType] PRIMARY KEY CLUSTERED 
(
	[AccountTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_Account]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_Account](
	[AccountId] [int] IDENTITY(1,1) NOT NULL,
	[AccountNo] [bigint] NULL,
	[AccountTypeId] [int] NOT NULL,
	[AccountCurrent_Balance] [decimal](18, 0) NULL,
	[Branch] [varchar](50) NULL,
	[Account_Open_Date] [date] NULL,
	[AccountStatus] [varchar](50) NULL,
	[No_Of_Loans] [int] NULL,
	[UserID] [int] NOT NULL,
	[Account_Close_Date] [date] NULL,
	[Sort_Code] [varchar](50) NULL,
 CONSTRAINT [PK_tb_Account] PRIMARY KEY CLUSTERED 
(
	[AccountId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_Beneficiary]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_Beneficiary](
	[BeneficiaryId] [int] IDENTITY(1,1) NOT NULL,
	[Beneficiary_Name] [varchar](50) NULL,
	[Beneficiary_AccountNo] [bigint] NULL,
	[Beneficiary_Bank] [varchar](50) NULL,
	[Beneficiary_Bank_Address] [varchar](max) NULL,
	[Beneficiary_Bank_Branch] [varchar](50) NULL,
	[Beneficiary_Sort_Code] [varchar](50) NULL,
	[Beneficiary_Swift_Code] [varchar](50) NULL,
	[Beneficiary_IBAN_No] [varchar](50) NULL,
	[CustomerID] [int] NOT NULL,
 CONSTRAINT [PK_tb_Beneficiary] PRIMARY KEY CLUSTERED 
(
	[BeneficiaryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_Customer]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_Customer](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [varchar](50) NULL,
	[LastName] [varchar](50) NULL,
	[Title] [varchar](50) NULL,
	[DOB] [date] NULL,
	[Gender] [varchar](50) NULL,
	[Address] [varchar](max) NULL,
	[City] [varchar](50) NULL,
	[Zip] [varchar](50) NULL,
	[IdNo] [varchar](max) NULL,
	[Branch] [varchar](50) NULL,
	[Email] [varchar](50) NULL,
	[MobileNo] [varchar](max) NULL,
	[Username] [varchar](50) NULL,
	[Password] [varchar](max) NULL,
	[RoleId] [int] NOT NULL,
	[Status] [varchar](50) NULL,
 CONSTRAINT [PK_tb_Customer] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_LoginDetails]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_LoginDetails](
	[Lid] [int] IDENTITY(1,1) NOT NULL,
	[LastLoginDate] [date] NULL,
	[LastLoginTime] [varchar](max) NULL,
	[Uid] [int] NULL,
	[TotalLogin] [int] NULL,
 CONSTRAINT [PK_tb_LoginDetails] PRIMARY KEY CLUSTERED 
(
	[Lid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_Roles]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_Roles](
	[RoleId] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [varchar](50) NULL,
 CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
/****** Object:  Table [dbo].[tb_Transaction]    Script Date: 25/05/2022 15:33:44 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[tb_Transaction](
	[TransactionID] [int] IDENTITY(1,1) NOT NULL,
	[Transaction_Date] [date] NULL,
	[Transaction_Amount] [decimal](18, 2) NULL,
	[Transaction_Type] [varchar](50) NULL,
	[Transaction_Remarks] [varchar](50) NULL,
	[Transaction_To_AccNo] [bigint] NULL,
	[Transaction_To_Name] [varchar](50) NULL,
	[Transaction_To_Bank] [varchar](50) NULL,
	[Transaction_To_Branch] [varchar](50) NULL,
	[Transaction_To_Bank_Address] [varchar](max) NULL,
	[Transaction_To_Sort_Code] [varchar](50) NULL,
	[Transaction_To_Swift_Code] [varchar](50) NULL,
	[Transaction_To_IBAN_No] [varchar](50) NULL,
	[CustomerID] [int] NOT NULL,
	[AccountNo] [int] NULL,
 CONSTRAINT [PK_tb_Transaction] PRIMARY KEY CLUSTERED 
(
	[TransactionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
ALTER TABLE [dbo].[tb_Account]  WITH CHECK ADD  CONSTRAINT [FK_tb_Account_AccountType] FOREIGN KEY([AccountTypeId])
REFERENCES [dbo].[AccountType] ([AccountTypeId])
GO
ALTER TABLE [dbo].[tb_Account] CHECK CONSTRAINT [FK_tb_Account_AccountType]
GO
ALTER TABLE [dbo].[tb_Account]  WITH CHECK ADD  CONSTRAINT [FK_tb_Account_tb_Customer] FOREIGN KEY([UserID])
REFERENCES [dbo].[tb_Customer] ([UserId])
GO
ALTER TABLE [dbo].[tb_Account] CHECK CONSTRAINT [FK_tb_Account_tb_Customer]
GO
ALTER TABLE [dbo].[tb_Beneficiary]  WITH CHECK ADD  CONSTRAINT [FK_tb_Beneficiary_tb_Customer] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[tb_Customer] ([UserId])
GO
ALTER TABLE [dbo].[tb_Beneficiary] CHECK CONSTRAINT [FK_tb_Beneficiary_tb_Customer]
GO
ALTER TABLE [dbo].[tb_Customer]  WITH CHECK ADD  CONSTRAINT [FK_tb_Customer_tb_Roles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[tb_Roles] ([RoleId])
GO
ALTER TABLE [dbo].[tb_Customer] CHECK CONSTRAINT [FK_tb_Customer_tb_Roles]
GO
ALTER TABLE [dbo].[tb_LoginDetails]  WITH CHECK ADD  CONSTRAINT [FK_tb_LoginDetails_tb_Customer] FOREIGN KEY([Uid])
REFERENCES [dbo].[tb_Customer] ([UserId])
GO
ALTER TABLE [dbo].[tb_LoginDetails] CHECK CONSTRAINT [FK_tb_LoginDetails_tb_Customer]
GO
ALTER TABLE [dbo].[tb_Transaction]  WITH CHECK ADD  CONSTRAINT [FK_tb_Transaction_tb_Customer] FOREIGN KEY([CustomerID])
REFERENCES [dbo].[tb_Customer] ([UserId])
GO
ALTER TABLE [dbo].[tb_Transaction] CHECK CONSTRAINT [FK_tb_Transaction_tb_Customer]
GO