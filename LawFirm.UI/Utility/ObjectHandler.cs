using System;
using LawFirm.Core.Interfaces;
using LawFirm.Core.DL.DB;

namespace LawFirm.UI.Utility
{
    /// <summary>
    /// Provides centralized access to all data-layer repository instances.
    /// Acts as a simple service locator — the UI layer retrieves repository
    /// objects through this class instead of creating them directly.
    /// </summary>
    /// <remarks>
    /// <para>
    /// SRP: This class has a single responsibility — managing the lifecycle
    /// and access of repository instances for the UI layer.
    /// </para>
    /// <para>
    /// DIP: The UI depends on interfaces (IUserRepository, etc.), not on
    /// concrete database classes. Swapping implementations (e.g., for testing
    /// or switching data sources) requires changing only this file.
    /// </para>
    /// </remarks>
    public static class ObjectHandler
    {
        // ────────────────────────────────────────────
        // Private repository instances (singleton per application lifecycle)
        // ────────────────────────────────────────────

        /// <summary>User repository instance.</summary>
        private static readonly IUserRepository userRepository = new UserRepositoryDB();

        /// <summary>Client repository instance.</summary>
        private static readonly IClientRepository clientRepository = new ClientRepositoryDB();

        /// <summary>Lawyer repository instance.</summary>
        private static readonly ILawyerRepository lawyerRepository = new LawyerRepositoryDB();

        /// <summary>Case repository instance.</summary>
        private static readonly ICaseRepository caseRepository = new CaseRepositoryDB();

        /// <summary>Hearing repository instance.</summary>
        private static readonly IHearingRepository hearingRepository = new HearingRepositoryDB();

        /// <summary>Document storage service instance.</summary>
        private static readonly IDocumentStorageService documentStorageService = new LawFirm.Core.DL.FH.DocumentStorageFH();

        /// <summary>Document repository instance with injected storage service.</summary>
        private static readonly IDocumentRepository documentRepository = new DocumentRepositoryDB(documentStorageService);

        /// <summary>Invoice repository instance.</summary>
        private static readonly IInvoiceRepository invoiceRepository = new InvoiceRepositoryDB();

        /// <summary>Reports repository instance.</summary>
        private static readonly IReportsRepository reportsRepository = new LawFirm.Core.DL.DB.ReportsRepositoryDB();

        // ────────────────────────────────────────────
        // Public Getters
        // ────────────────────────────────────────────

        /// <summary>
        /// Gets the user repository for managing user-related data operations.
        /// </summary>
        /// <returns>An <see cref="IUserRepository"/> implementation.</returns>
        public static IUserRepository GetUserRepository()
        {
            return userRepository;
        }

        /// <summary>
        /// Gets the client repository for managing client-related data operations.
        /// </summary>
        /// <returns>An <see cref="IClientRepository"/> implementation.</returns>
        public static IClientRepository GetClientRepository()
        {
            return clientRepository;
        }

        /// <summary>
        /// Gets the lawyer repository for managing lawyer-related data operations.
        /// </summary>
        /// <returns>An <see cref="ILawyerRepository"/> implementation.</returns>
        public static ILawyerRepository GetLawyerRepository()
        {
            return lawyerRepository;
        }

        /// <summary>
        /// Gets the case repository for managing case-related data operations.
        /// </summary>
        /// <returns>An <see cref="ICaseRepository"/> implementation.</returns>
        public static ICaseRepository GetCaseRepository()
        {
            return caseRepository;
        }

        /// <summary>
        /// Gets the hearing repository for managing hearing-related data operations.
        /// </summary>
        /// <returns>An <see cref="IHearingRepository"/> implementation.</returns>
        public static IHearingRepository GetHearingRepository()
        {
            return hearingRepository;
        }

        /// <summary>
        /// Gets the document storage service for physical file operations.
        /// </summary>
        /// <returns>An <see cref="IDocumentStorageService"/> implementation.</returns>
        public static IDocumentStorageService GetDocumentStorageService()
        {
            return documentStorageService;
        }

        /// <summary>
        /// Gets the document repository for managing document metadata.
        /// </summary>
        /// <returns>An <see cref="IDocumentRepository"/> implementation.</returns>
        public static IDocumentRepository GetDocumentRepository()
        {
            return documentRepository;
        }

        /// <summary>
        /// Gets the invoice repository for managing financial data operations.
        /// </summary>
        /// <returns>An <see cref="IInvoiceRepository"/> implementation.</returns>
        public static IInvoiceRepository GetInvoiceRepository()
        {
            return invoiceRepository;
        }

        /// <summary>
        /// Gets the reports repository for analytical queries.
        /// </summary>
        /// <returns>An <see cref="IReportsRepository"/> implementation.</returns>
        public static IReportsRepository GetReportsRepository()
        {
            return reportsRepository;
        }
    }
}

