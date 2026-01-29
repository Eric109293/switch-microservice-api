using App.Domain.Common.Models;

namespace App.Domain.Applications;

public sealed class Application : BaseAuditableEntity
{
    private Application()
    {
    }

    private Application(
        string timestamp,
        string emailAddress,
        string region,
        string city,
        string barangay,
        string referredBy,
        string firstName,
        string middleName,
        string lastName,
        string mobileNumber,
        string secondaryMobileNumber,
        string installationAddress,
        string landmark,
        string desiredPlan,
        string proofOfBilling,
        string governmentValidId,
        string secondGovernmentValidId,
        string houseFrontPicture,
        string termsAndConditionsAgreement,
        string firstNearestLandmark,
        string secondNearestLandmark,
        string applicablePromo,
        string documentPicture,
        string referrersAccountNumber,
        string applyingFor,
        string status,
        string visitBy,
        string visitWith,
        string visitWithOther,
        string remarks,
        string modifiedBy,
        string modifiedDate,
        string userEmail)
    {
        Timestamp = timestamp;
        EmailAddress = emailAddress;
        Region = region;
        City = city;
        Barangay = barangay;
        ReferredBy = referredBy;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        MobileNumber = mobileNumber;
        SecondaryMobileNumber = secondaryMobileNumber;
        InstallationAddress = installationAddress;
        Landmark = landmark;
        DesiredPlan = desiredPlan;
        ProofOfBilling = proofOfBilling;
        GovernmentValidId = governmentValidId;
        SecondGovernmentValidId = secondGovernmentValidId;
        HouseFrontPicture = houseFrontPicture;
        TermsAndConditionsAgreement = termsAndConditionsAgreement;
        FirstNearestLandmark = firstNearestLandmark;
        SecondNearestLandmark = secondNearestLandmark;
        ApplicablePromo = applicablePromo;
        DocumentPicture = documentPicture;
        ReferrersAccountNumber = referrersAccountNumber;
        ApplyingFor = applyingFor;
        Status = status;
        VisitBy = visitBy;
        VisitWith = visitWith;
        VisitWithOther = visitWithOther;
        Remarks = remarks;
        ModifiedBy = modifiedBy;
        ModifiedDate = modifiedDate;
        UserEmail = userEmail;
    }

    public string Timestamp { get; private set; } = string.Empty;
    public string EmailAddress { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Barangay { get; private set; } = string.Empty;
    public string ReferredBy { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string MiddleName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string MobileNumber { get; private set; } = string.Empty;
    public string SecondaryMobileNumber { get; private set; } = string.Empty;
    public string InstallationAddress { get; private set; } = string.Empty;
    public string Landmark { get; private set; } = string.Empty;
    public string DesiredPlan { get; private set; } = string.Empty;
    public string ProofOfBilling { get; private set; } = string.Empty;
    public string GovernmentValidId { get; private set; } = string.Empty;
    public string SecondGovernmentValidId { get; private set; } = string.Empty;
    public string HouseFrontPicture { get; private set; } = string.Empty;
    public string TermsAndConditionsAgreement { get; private set; } = string.Empty;
    public string FirstNearestLandmark { get; private set; } = string.Empty;
    public string SecondNearestLandmark { get; private set; } = string.Empty;
    public string ApplicablePromo { get; private set; } = string.Empty;
    public string DocumentPicture { get; private set; } = string.Empty;
    public string ReferrersAccountNumber { get; private set; } = string.Empty;
    public string ApplyingFor { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public string VisitBy { get; private set; } = string.Empty;
    public string VisitWith { get; private set; } = string.Empty;
    public string VisitWithOther { get; private set; } = string.Empty;
    public string Remarks { get; private set; } = string.Empty;
    public string ModifiedBy { get; private set; } = string.Empty;
    public string ModifiedDate { get; private set; } = string.Empty;
    public string UserEmail { get; private set; } = string.Empty;

    public static Application Create(
        string timestamp,
        string emailAddress,
        string region,
        string city,
        string barangay,
        string referredBy,
        string firstName,
        string middleName,
        string lastName,
        string mobileNumber,
        string secondaryMobileNumber,
        string installationAddress,
        string landmark,
        string desiredPlan,
        string proofOfBilling,
        string governmentValidId,
        string secondGovernmentValidId,
        string houseFrontPicture,
        string termsAndConditionsAgreement,
        string firstNearestLandmark,
        string secondNearestLandmark,
        string applicablePromo,
        string documentPicture,
        string referrersAccountNumber,
        string applyingFor,
        string status,
        string visitBy,
        string visitWith,
        string visitWithOther,
        string remarks,
        string modifiedBy,
        string modifiedDate,
        string userEmail)
    {
        return new Application(
            timestamp,
            emailAddress,
            region,
            city,
            barangay,
            referredBy,
            firstName,
            middleName,
            lastName,
            mobileNumber,
            secondaryMobileNumber,
            installationAddress,
            landmark,
            desiredPlan,
            proofOfBilling,
            governmentValidId,
            secondGovernmentValidId,
            houseFrontPicture,
            termsAndConditionsAgreement,
            firstNearestLandmark,
            secondNearestLandmark,
            applicablePromo,
            documentPicture,
            referrersAccountNumber,
            applyingFor,
            status,
            visitBy,
            visitWith,
            visitWithOther,
            remarks,
            modifiedBy,
            modifiedDate,
            userEmail);
    }

    public void Update(
        string emailAddress,
        string region,
        string city,
        string barangay,
        string referredBy,
        string firstName,
        string middleName,
        string lastName,
        string mobileNumber,
        string secondaryMobileNumber,
        string installationAddress,
        string landmark,
        string desiredPlan,
        string proofOfBilling,
        string governmentValidId,
        string secondGovernmentValidId,
        string houseFrontPicture,
        string termsAndConditionsAgreement,
        string firstNearestLandmark,
        string secondNearestLandmark,
        string applicablePromo,
        string documentPicture,
        string referrersAccountNumber,
        string applyingFor,
        string status,
        string visitBy,
        string visitWith,
        string visitWithOther,
        string remarks,
        string modifiedBy,
        string modifiedDate,
        string userEmail)
    {
        EmailAddress = emailAddress;
        Region = region;
        City = city;
        Barangay = barangay;
        ReferredBy = referredBy;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        MobileNumber = mobileNumber;
        SecondaryMobileNumber = secondaryMobileNumber;
        InstallationAddress = installationAddress;
        Landmark = landmark;
        DesiredPlan = desiredPlan;
        ProofOfBilling = proofOfBilling;
        GovernmentValidId = governmentValidId;
        SecondGovernmentValidId = secondGovernmentValidId;
        HouseFrontPicture = houseFrontPicture;
        TermsAndConditionsAgreement = termsAndConditionsAgreement;
        FirstNearestLandmark = firstNearestLandmark;
        SecondNearestLandmark = secondNearestLandmark;
        ApplicablePromo = applicablePromo;
        DocumentPicture = documentPicture;
        ReferrersAccountNumber = referrersAccountNumber;
        ApplyingFor = applyingFor;
        Status = status;
        VisitBy = visitBy;
        VisitWith = visitWith;
        VisitWithOther = visitWithOther;
        Remarks = remarks;
        ModifiedBy = modifiedBy;
        ModifiedDate = modifiedDate;
        UserEmail = userEmail;
    }
}
