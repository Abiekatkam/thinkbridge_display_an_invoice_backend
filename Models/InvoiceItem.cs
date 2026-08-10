namespace display_an_invoice_backend.Models
{
    public class InvoiceItem
    {
        public int ItemID { get; set; }

        public int InvoiceID { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public Invoice? Invoice { get; set; }
    }
}
