namespace _2230673Mesa_Mohloane_MVC.ViewModels
{
    public class InvoiceViewModel
    {
        // The ID of the tender this invoice is linked to
        public int TenderId { get; set; }
        // The final total amount being charged in the invoice
        public decimal TotalAmount { get; set; }
    }
}
