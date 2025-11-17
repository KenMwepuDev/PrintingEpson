using PrintingEpson.Models;

namespace PrintingEpson.Services;

public class ReceiptTemplateService
{
    public Receipt CreateSampleReceipt()
    {
        var receipt = new Receipt
        {
            OrganisationName = "My Restaurant",
            Adresse1 = "123 Main Street",
            Adresse2 = "City, State 12345",
            Phone1 = "(555) 123-4567",
            Phone2 = "(555) 987-6543",
            RCCM = "RC123456789",
            IdOrganisation = "ORG001",
            NumeroImpot = "IMP987654321",
            LogoPath = "images/logo.png",
            TableName = "Table 1",
            Date = DateTime.Now,
            Time = DateTime.Now,
            ThanksMessage = "Visit us again soon!"
        };

        // Add sample items
        receipt.Items.AddRange(new[]
        {
            new ReceiptItem
            {
                ProductName = "Coffee",
                Qte = 2,
                Price = 3.50m
            },
            new ReceiptItem
            {
                ProductName = "Sandwich",
                Qte = 1,
                Price = 8.99m
            },
            new ReceiptItem
            {
                ProductName = "Cookie",
                Qte = 3,
                Price = 1.25m
            }
        });

        // Calculate totals
        receipt.Total = receipt.Items.Sum(item => item.Total);
        receipt.NetTotal = receipt.Total;

        return receipt;
    }

    public Receipt CreateCustomReceipt(string organisationName, string adresse1, string adresse2, 
        string phone1, string phone2, string tableName, List<ReceiptItem> items, string? thanksMessage = null)
    {
        var receipt = new Receipt
        {
            OrganisationName = organisationName,
            Adresse1 = adresse1,
            Adresse2 = adresse2,
            Phone1 = phone1,
            Phone2 = phone2,
            LogoPath = "images/logo.png",
            TableName = tableName,
            Date = DateTime.Now,
            Time = DateTime.Now,
            Items = items,
            ThanksMessage = thanksMessage ?? "Thank you for your business!"
        };

        // Calculate totals
        receipt.Total = receipt.Items.Sum(item => item.Total);
        receipt.NetTotal = receipt.Total;

        return receipt;
    }
}
