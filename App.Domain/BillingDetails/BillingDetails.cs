using App.Domain.Common.Models;

namespace App.Domain.BillingDetails;

public sealed class BillingDetails : BaseAuditableEntity
{
    private BillingDetails()
    {
    }

    private BillingDetails(
        long? accountNo,
        DateTime? dateInstalled,
        string fullName,
        string contactNumber,
        string emailAddress,
        string address,
        string location,
        string plan,
        string provider,
        decimal? accountBalance,
        DateTime? balanceUpdateDate,
        string username,
        string connectionType,
        string routerModemSn,
        string ip,
        string lcp,
        string nap,
        string port,
        string vlan,
        string lcpNap,
        string status,
        string group,
        long? splynxId,
        long? mikrotikId,
        string modifiedBy,
        DateTime? modifiedDate,
        string userEmail,
        int? billingDay,
        string billingStatus,
        string deliveryStatus,
        string routerModel,
        string barangay,
        string city,
        string region,
        string lcpNapPort,
        string usageType,
        string renter,
        string attachment1,
        string attachment2,
        string attachment3,
        string referredBy,
        string secondContactNumber,
        string addressCoordinates,
        string referrersAccountNumber)
    {
        AccountNo = accountNo;
        DateInstalled = dateInstalled;
        FullName = fullName;
        ContactNumber = contactNumber;
        EmailAddress = emailAddress;
        Address = address;
        Location = location;
        Plan = plan;
        Provider = provider;
        AccountBalance = accountBalance;
        BalanceUpdateDate = balanceUpdateDate;
        Username = username;
        ConnectionType = connectionType;
        RouterModemSn = routerModemSn;
        Ip = ip;
        Lcp = lcp;
        Nap = nap;
        Port = port;
        Vlan = vlan;
        LcpNap = lcpNap;
        Status = status;
        Group = group;
        SplynxId = splynxId;
        MikrotikId = mikrotikId;
        ModifiedBy = modifiedBy;
        ModifiedDate = modifiedDate;
        UserEmail = userEmail;
        BillingDay = billingDay;
        BillingStatus = billingStatus;
        DeliveryStatus = deliveryStatus;
        RouterModel = routerModel;
        Barangay = barangay;
        City = city;
        Region = region;
        LcpNapPort = lcpNapPort;
        UsageType = usageType;
        Renter = renter;
        Attachment1 = attachment1;
        Attachment2 = attachment2;
        Attachment3 = attachment3;
        ReferredBy = referredBy;
        SecondContactNumber = secondContactNumber;
        AddressCoordinates = addressCoordinates;
        ReferrersAccountNumber = referrersAccountNumber;
    }

    public long? AccountNo { get; private set; }
    public DateTime? DateInstalled { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string ContactNumber { get; private set; } = string.Empty;
    public string EmailAddress { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public string Plan { get; private set; } = string.Empty;
    public string Provider { get; private set; } = string.Empty;
    public decimal? AccountBalance { get; private set; }
    public DateTime? BalanceUpdateDate { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string ConnectionType { get; private set; } = string.Empty;
    public string RouterModemSn { get; private set; } = string.Empty;
    public string Ip { get; private set; } = string.Empty;
    public string Lcp { get; private set; } = string.Empty;
    public string Nap { get; private set; } = string.Empty;
    public string Port { get; private set; } = string.Empty;
    public string Vlan { get; private set; } = string.Empty;
    public string LcpNap { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;
    public string Group { get; private set; } = string.Empty;
    public long? SplynxId { get; private set; }
    public long? MikrotikId { get; private set; }
    public string ModifiedBy { get; private set; } = string.Empty;
    public DateTime? ModifiedDate { get; private set; }
    public string UserEmail { get; private set; } = string.Empty;
    public int? BillingDay { get; private set; }
    public string BillingStatus { get; private set; } = string.Empty;
    public string DeliveryStatus { get; private set; } = string.Empty;
    public string RouterModel { get; private set; } = string.Empty;
    public string Barangay { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Region { get; private set; } = string.Empty;
    public string LcpNapPort { get; private set; } = string.Empty;
    public string UsageType { get; private set; } = string.Empty;
    public string Renter { get; private set; } = string.Empty;
    public string Attachment1 { get; private set; } = string.Empty;
    public string Attachment2 { get; private set; } = string.Empty;
    public string Attachment3 { get; private set; } = string.Empty;
    public string ReferredBy { get; private set; } = string.Empty;
    public string SecondContactNumber { get; private set; } = string.Empty;
    public string AddressCoordinates { get; private set; } = string.Empty;
    public string ReferrersAccountNumber { get; private set; } = string.Empty;

    public static BillingDetails Create(
        long? accountNo,
        DateTime? dateInstalled,
        string fullName,
        string contactNumber,
        string emailAddress,
        string address,
        string location,
        string plan,
        string provider,
        decimal? accountBalance,
        DateTime? balanceUpdateDate,
        string username,
        string connectionType,
        string routerModemSn,
        string ip,
        string lcp,
        string nap,
        string port,
        string vlan,
        string lcpNap,
        string status,
        string group,
        long? splynxId,
        long? mikrotikId,
        string modifiedBy,
        DateTime? modifiedDate,
        string userEmail,
        int? billingDay,
        string billingStatus,
        string deliveryStatus,
        string routerModel,
        string barangay,
        string city,
        string region,
        string lcpNapPort,
        string usageType,
        string renter,
        string attachment1,
        string attachment2,
        string attachment3,
        string referredBy,
        string secondContactNumber,
        string addressCoordinates,
        string referrersAccountNumber)
    {
        return new BillingDetails(
            accountNo,
            dateInstalled,
            fullName,
            contactNumber,
            emailAddress,
            address,
            location,
            plan,
            provider,
            accountBalance,
            balanceUpdateDate,
            username,
            connectionType,
            routerModemSn,
            ip,
            lcp,
            nap,
            port,
            vlan,
            lcpNap,
            status,
            group,
            splynxId,
            mikrotikId,
            modifiedBy,
            modifiedDate,
            userEmail,
            billingDay,
            billingStatus,
            deliveryStatus,
            routerModel,
            barangay,
            city,
            region,
            lcpNapPort,
            usageType,
            renter,
            attachment1,
            attachment2,
            attachment3,
            referredBy,
            secondContactNumber,
            addressCoordinates,
            referrersAccountNumber);
    }

    public void Update(
        long? accountNo,
        DateTime? dateInstalled,
        string fullName,
        string contactNumber,
        string emailAddress,
        string address,
        string location,
        string plan,
        string provider,
        decimal? accountBalance,
        DateTime? balanceUpdateDate,
        string username,
        string connectionType,
        string routerModemSn,
        string ip,
        string lcp,
        string nap,
        string port,
        string vlan,
        string lcpNap,
        string status,
        string group,
        long? splynxId,
        long? mikrotikId,
        string modifiedBy,
        DateTime? modifiedDate,
        string userEmail,
        int? billingDay,
        string billingStatus,
        string deliveryStatus,
        string routerModel,
        string barangay,
        string city,
        string region,
        string lcpNapPort,
        string usageType,
        string renter,
        string attachment1,
        string attachment2,
        string attachment3,
        string referredBy,
        string secondContactNumber,
        string addressCoordinates,
        string referrersAccountNumber)
    {
        AccountNo = accountNo;
        DateInstalled = dateInstalled;
        FullName = fullName;
        ContactNumber = contactNumber;
        EmailAddress = emailAddress;
        Address = address;
        Location = location;
        Plan = plan;
        Provider = provider;
        AccountBalance = accountBalance;
        BalanceUpdateDate = balanceUpdateDate;
        Username = username;
        ConnectionType = connectionType;
        RouterModemSn = routerModemSn;
        Ip = ip;
        Lcp = lcp;
        Nap = nap;
        Port = port;
        Vlan = vlan;
        LcpNap = lcpNap;
        Status = status;
        Group = group;
        SplynxId = splynxId;
        MikrotikId = mikrotikId;
        ModifiedBy = modifiedBy;
        ModifiedDate = modifiedDate;
        UserEmail = userEmail;
        BillingDay = billingDay;
        BillingStatus = billingStatus;
        DeliveryStatus = deliveryStatus;
        RouterModel = routerModel;
        Barangay = barangay;
        City = city;
        Region = region;
        LcpNapPort = lcpNapPort;
        UsageType = usageType;
        Renter = renter;
        Attachment1 = attachment1;
        Attachment2 = attachment2;
        Attachment3 = attachment3;
        ReferredBy = referredBy;
        SecondContactNumber = secondContactNumber;
        AddressCoordinates = addressCoordinates;
        ReferrersAccountNumber = referrersAccountNumber;
    }
}
