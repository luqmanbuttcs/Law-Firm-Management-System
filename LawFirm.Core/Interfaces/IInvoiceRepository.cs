using System.Collections.Generic;
using LawFirm.Core.BL;

namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for invoice-related data operations.
    /// </summary>
    /// <remarks>
    /// ISP: Contains only invoice operations.
    /// </remarks>
    public interface IInvoiceRepository
    {
        /// <summary>
        /// Generates a new invoice.
        /// </summary>
        bool GenerateInvoice(InvoiceBL inv);

        /// <summary>
        /// Retrieves a single invoice by its ID.
        /// </summary>
        InvoiceBL GetInvoiceByID(int invoiceID);

        /// <summary>
        /// Retrieves all invoices across the system.
        /// </summary>
        List<InvoiceBL> GetAllInvoices();

        /// <summary>
        /// Retrieves all invoices for a specific client.
        /// </summary>
        List<InvoiceBL> GetInvoicesByClient(int clientID);

        /// <summary>
        /// Retrieves all invoices associated with a specific case.
        /// </summary>
        List<InvoiceBL> GetInvoicesByCase(int caseID);

        /// <summary>
        /// Marks an invoice as paid.
        /// </summary>
        bool MarkAsPaid(int invoiceID);

        /// <summary>
        /// Cancels an invoice.
        /// </summary>
        bool CancelInvoice(int invoiceID);

        /// <summary>
        /// Retrieves all invoices that are unpaid and past their due date.
        /// </summary>
        List<InvoiceBL> GetOverdueInvoices();
    }
}
