USE [SWITCH]
GO

/****** Object:  Table [dbo].[Application]    Script Date: 24/01/2026 12:41:52 pm ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Application](
	[Timestamp] [nvarchar](255) NULL,
	[EmailAddress] [nvarchar](255) NULL,
	[Region] [nvarchar](255) NULL,
	[City] [nvarchar](255) NULL,
	[Barangay] [nvarchar](255) NULL,
	[Referredby] [nvarchar](255) NULL,
	[FirstName] [nvarchar](255) NULL,
	[MiddleName] [nvarchar](255) NULL,
	[LastName] [nvarchar](255) NULL,
	[MobileNumber] [nvarchar](255) NULL,
	[SecondaryMobileNumber] [nvarchar](255) NULL,
	[InstallationAddress] [nvarchar](255) NULL,
	[Landmark] [nvarchar](255) NULL,
	[DesiredPlan] [nvarchar](255) NULL,
	[ProofofBilling] [nvarchar](255) NULL,
	[GovernmentValidID] [nvarchar](255) NULL,
	[2ndGovernmentValidID] [nvarchar](255) NULL,
	[HouseFrontPicture] [nvarchar](255) NULL,
	[Iagreetothetermsandconditions] [nvarchar](255) NULL,
	[FirstNearestlandmark] [nvarchar](255) NULL,
	[SecondNearestlandmark] [nvarchar](255) NULL,
	[Selecttheapplicablepromo] [nvarchar](255) NULL,
	[Attachthepictureofyourdocument] [nvarchar](255) NULL,
	[ReferrersAccountNumber] [nvarchar](255) NULL,
	[Applyingfor] [nvarchar](255) NULL,
	[Status] [nvarchar](255) NULL,
	[VisitBy] [nvarchar](255) NULL,
	[VisitWith] [nvarchar](255) NULL,
	[VisitWith_Other] [nvarchar](255) NULL,
	[Remarks] [nvarchar](255) NULL,
	[ModifiedBy] [nvarchar](255) NULL,
	[ModifiedDate] [nvarchar](255) NULL,
	[UserEmail] [nvarchar](255) NULL
) ON [PRIMARY]
GO


