using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using QCteam.Modules.Catalog.Domain;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Identity.Domain;
using QCteam.Modules.Inspections.Domain;
using QCteam.SharedKernel;

namespace QCteam.Infrastructure;

public class AppDbContext : IdentityUserContext<User, Guid>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductSupplier> ProductSuppliers => Set<ProductSupplier>();

    public DbSet<ProductPhoto> ProductPhotos => Set<ProductPhoto>();

    public DbSet<Dictionary> Dictionaries => Set<Dictionary>();

    public DbSet<DictionaryItem> DictionaryItems => Set<DictionaryItem>();

    public DbSet<DefectType> DefectTypes => Set<DefectType>();

    public DbSet<Specification> Specifications => Set<Specification>();

    public DbSet<TemporarySpecification> TemporarySpecifications => Set<TemporarySpecification>();

    public DbSet<InspectionType> InspectionTypes => Set<InspectionType>();

    public DbSet<FormTemplate> FormTemplates => Set<FormTemplate>();

    public DbSet<FormModule> FormModules => Set<FormModule>();

    public DbSet<FormField> FormFields => Set<FormField>();

    public DbSet<FormModuleDefect> FormModuleDefects => Set<FormModuleDefect>();

    public DbSet<Inspection> Inspections => Set<Inspection>();

    public DbSet<InspectionAnswer> InspectionAnswers => Set<InspectionAnswer>();

    public DbSet<InspectionMeasurement> InspectionMeasurements => Set<InspectionMeasurement>();

    public DbSet<InspectionRemark> InspectionRemarks => Set<InspectionRemark>();

    public DbSet<InspectionPallet> InspectionPallets => Set<InspectionPallet>();

    public DbSet<InspectionPhoto> InspectionPhotos => Set<InspectionPhoto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("suppliers", "catalog");
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.HasQueryFilter(s => s.DeletedAt == null);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories", "catalog");
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            // ParentId wskazuje na inną kategorię; Restrict = baza nie pozwoli usunąć rodzica, który ma dzieci
            entity.HasOne<Category>().WithMany().HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(c => c.DeletedAt == null);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", "catalog");
            entity.Property(p => p.ArticleId).IsRequired().HasMaxLength(50);
            // numer artykułu jest unikalny także dla nieaktywnych produktów
            entity.HasIndex(p => p.ArticleId).IsUnique();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.BarcodeCu).HasMaxLength(50);
            entity.Property(p => p.BarcodeTu).HasMaxLength(50);
            // kody kreskowe są unikalne; w PostgreSQL wiele wartości NULL nie koliduje, więc produkty bez kodu są dozwolone
            entity.HasIndex(p => p.BarcodeCu).IsUnique();
            entity.HasIndex(p => p.BarcodeTu).IsUnique();
            entity.Property(p => p.WeightPerCu).HasPrecision(10, 3);
            entity.Property(p => p.ConsumerAppUrl).HasMaxLength(500);
            // Restrict = baza nie pozwoli fizycznie usunąć kategorii, do której należą produkty
            entity.HasOne<Category>().WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(p => p.DeletedAt == null);
        });

        modelBuilder.Entity<ProductSupplier>(entity =>
        {
            entity.ToTable("product_suppliers", "catalog");
            entity.HasOne<Product>().WithMany().HasForeignKey(ps => ps.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Supplier>().WithMany().HasForeignKey(ps => ps.SupplierId).OnDelete(DeleteBehavior.Restrict);
            // para produkt + dostawca jest unikalna tylko wśród nieusuniętych, więc po usunięciu można dodać ją ponownie
            entity.HasIndex(ps => new { ps.ProductId, ps.SupplierId })
                .IsUnique()
                .HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(ps => ps.DeletedAt == null);
        });

        modelBuilder.Entity<ProductPhoto>(entity =>
        {
            entity.ToTable("product_photos", "catalog");
            // w bazie tylko klucze plików, same pliki leżą w magazynie (IFileStorage)
            entity.Property(p => p.FileKey).IsRequired().HasMaxLength(500);
            entity.Property(p => p.ThumbKey).IsRequired().HasMaxLength(500);
            entity.HasOne<Product>().WithMany().HasForeignKey(p => p.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(p => p.DeletedAt == null);
        });

        modelBuilder.Entity<Dictionary>(entity =>
        {
            entity.ToTable("dictionaries", "catalog");
            entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
            entity.HasQueryFilter(d => d.DeletedAt == null);
        });

        modelBuilder.Entity<DictionaryItem>(entity =>
        {
            entity.ToTable("dictionary_items", "catalog");
            entity.Property(i => i.Value).IsRequired().HasMaxLength(200);
            // Restrict = baza nie pozwoli fizycznie usunąć słownika, który ma pozycje
            entity.HasOne<Dictionary>().WithMany().HasForeignKey(i => i.DictionaryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(i => i.DeletedAt == null);
        });

        modelBuilder.Entity<DefectType>(entity =>
        {
            entity.ToTable("defect_types", "catalog");
            entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Tolerance).HasPrecision(6, 2);
            // drzewo usterek: Restrict = baza nie pozwoli fizycznie usunąć usterki, która ma podusterki
            entity.HasOne<DefectType>().WithMany().HasForeignKey(d => d.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Category>().WithMany().HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Product>().WithMany().HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            // usterka jest ogólna albo przypisana do kategorii albo do produktu, nigdy do obu (zabezpieczenie w bazie)
            entity.ToTable(t => t.HasCheckConstraint("CK_defect_types_single_scope", "\"CategoryId\" IS NULL OR \"ProductId\" IS NULL"));
            entity.HasQueryFilter(d => d.DeletedAt == null);
        });

        modelBuilder.Entity<Specification>(entity =>
        {
            entity.ToTable("specifications", "catalog");
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Unit).IsRequired().HasMaxLength(50);
            // enum zapisany jako tekst (Piece, Cu, Tu), pilnowany przez CHECK
            entity.Property(s => s.Basis).HasConversion<string>().HasMaxLength(10);
            entity.Property(s => s.Min).HasPrecision(12, 3);
            entity.Property(s => s.Max).HasPrecision(12, 3);
            entity.HasOne<Product>().WithMany().HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Category>().WithMany().HasForeignKey(s => s.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                // norma należy do produktu ALBO do kategorii (dokładnie jedno z dwóch)
                t.HasCheckConstraint("CK_specifications_single_owner", "(\"ProductId\" IS NULL) <> (\"CategoryId\" IS NULL)");
                // co najmniej jedna granica, a gdy są obie, min nie jest większe od max
                t.HasCheckConstraint("CK_specifications_limits", "(\"Min\" IS NOT NULL OR \"Max\" IS NOT NULL) AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")");
                t.HasCheckConstraint("CK_specifications_basis", "\"Basis\" IN ('Piece', 'Cu', 'Tu')");
            });
            entity.HasQueryFilter(s => s.DeletedAt == null);
        });

        modelBuilder.Entity<TemporarySpecification>(entity =>
        {
            entity.ToTable("temporary_specifications", "catalog");
            entity.Property(t => t.SpecName).HasMaxLength(200);
            entity.Property(t => t.Unit).IsRequired().HasMaxLength(50);
            entity.Property(t => t.Note).HasMaxLength(500);
            entity.Property(t => t.Min).HasPrecision(12, 3);
            entity.Property(t => t.Max).HasPrecision(12, 3);
            // enum zapisany jako tekst (Expired, Replaced, Cleared), pilnowany przez CHECK
            entity.Property(t => t.EndedHow).HasConversion<string>().HasMaxLength(10);
            entity.HasOne<Specification>().WithMany().HasForeignKey(t => t.SpecificationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Product>().WithMany().HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Category>().WithMany().HasForeignKey(t => t.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                // jeden właściciel: produkt albo kategoria
                t.HasCheckConstraint("CK_temporary_specifications_single_owner", "(\"ProductId\" IS NULL) <> (\"CategoryId\" IS NULL)");
                // cel: istniejąca norma albo nazwa normy
                t.HasCheckConstraint("CK_temporary_specifications_target", "\"SpecificationId\" IS NOT NULL OR \"SpecName\" IS NOT NULL");
                t.HasCheckConstraint("CK_temporary_specifications_limits", "(\"Min\" IS NOT NULL OR \"Max\" IS NOT NULL) AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")");
                // koniec i jego powód idą w parze
                t.HasCheckConstraint("CK_temporary_specifications_ended", "(\"EndedAt\" IS NULL) = (\"EndedHow\" IS NULL)");
                t.HasCheckConstraint("CK_temporary_specifications_ended_how", "\"EndedHow\" IS NULL OR \"EndedHow\" IN ('Expired', 'Replaced', 'Cleared')");
            });
            entity.HasQueryFilter(t => t.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionType>(entity =>
        {
            entity.ToTable("inspection_types", "forms");
            entity.Property(t => t.Name).IsRequired().HasMaxLength(200);
            // nazwa jest unikalna wśród nieusuniętych (także nieaktywnych)
            entity.HasIndex(t => t.Name).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.Color).HasMaxLength(7);
            // enum zapisany jako tekst (None, Optional, Required), pilnowany przez CHECK
            entity.Property(t => t.ReasonMode).HasConversion<string>().HasMaxLength(10);
            // lista powodów to jedna kolumna jsonb
            entity.Property(t => t.Reasons).HasColumnType("jsonb");
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_inspection_types_reason_mode", "\"ReasonMode\" IN ('None', 'Optional', 'Required')");
                // powody są wtedy i tylko wtedy, gdy tryb powodów nie jest None
                t.HasCheckConstraint("CK_inspection_types_reasons", "(\"ReasonMode\" = 'None') = (jsonb_array_length(\"Reasons\") = 0)");
                t.HasCheckConstraint("CK_inspection_types_color", "\"Color\" IS NULL OR \"Color\" ~ '^#[0-9A-Fa-f]{6}$'");
            });
            entity.HasQueryFilter(t => t.DeletedAt == null);
        });

        modelBuilder.Entity<FormTemplate>(entity =>
        {
            entity.ToTable("form_templates", "forms");
            // enum zapisany jako tekst (Global, Category, Product), pilnowany przez CHECK
            entity.Property(t => t.Scope).HasConversion<string>().HasMaxLength(10);
            entity.HasOne<InspectionType>().WithMany().HasForeignKey(t => t.InspectionTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Category>().WithMany().HasForeignKey(t => t.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Product>().WithMany().HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<FormTemplate>().WithMany().HasForeignKey(t => t.CopiedFromTemplateId).OnDelete(DeleteBehavior.Restrict);
            // zmiany względem warstw wyżej to jedna kolumna jsonb
            entity.Property(t => t.Overrides)
                .HasColumnType("jsonb")
                .HasDefaultValueSql("'{\"Hidden\":[],\"Fields\":{},\"Tolerances\":[]}'")
                .HasConversion(
                    v => FormTemplateOverridesJson.Serialize(v),
                    v => FormTemplateOverridesJson.Deserialize(v),
                    new ValueComparer<FormTemplateOverrides>(
                        (a, b) => FormTemplateOverridesJson.Serialize(a!) == FormTemplateOverridesJson.Serialize(b!),
                        v => FormTemplateOverridesJson.Serialize(v).GetHashCode(),
                        v => FormTemplateOverridesJson.Deserialize(FormTemplateOverridesJson.Serialize(v))));
            // jeden szablon globalny na typ inspekcji (wśród nieusuniętych)
            entity.HasIndex(t => t.InspectionTypeId)
                .IsUnique()
                .HasDatabaseName("IX_form_templates_global")
                .HasFilter("\"Scope\" = 'Global' AND \"DeletedAt\" IS NULL");
            // jeden szablon na typ inspekcji i kategorię albo produkt (wśród nieusuniętych)
            entity.HasIndex(t => new { t.InspectionTypeId, t.CategoryId })
                .IsUnique()
                .HasDatabaseName("IX_form_templates_category")
                .HasFilter("\"Scope\" = 'Category' AND \"DeletedAt\" IS NULL");
            entity.HasIndex(t => new { t.InspectionTypeId, t.ProductId })
                .IsUnique()
                .HasDatabaseName("IX_form_templates_product")
                .HasFilter("\"Scope\" = 'Product' AND \"DeletedAt\" IS NULL");
            entity.ToTable(t =>
            {
                // skąd skopiowano i kiedy idzie w parze
                t.HasCheckConstraint("CK_form_templates_copied", "(\"CopiedFromTemplateId\" IS NULL) = (\"CopiedAt\" IS NULL)");
                t.HasCheckConstraint("CK_form_templates_scope", "\"Scope\" IN ('Global', 'Category', 'Product')");
                // warstwa i jej cel idą w parze: Global bez celu, Category tylko z kategorią, Product tylko z produktem
                t.HasCheckConstraint("CK_form_templates_target",
                    "(\"Scope\" = 'Global' AND \"CategoryId\" IS NULL AND \"ProductId\" IS NULL) OR " +
                    "(\"Scope\" = 'Category' AND \"CategoryId\" IS NOT NULL AND \"ProductId\" IS NULL) OR " +
                    "(\"Scope\" = 'Product' AND \"CategoryId\" IS NULL AND \"ProductId\" IS NOT NULL)");
            });
            entity.HasQueryFilter(t => t.DeletedAt == null);
        });

        modelBuilder.Entity<FormModule>(entity =>
        {
            entity.ToTable("form_modules", "forms");
            entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
            entity.HasOne<FormTemplate>().WithMany().HasForeignKey(m => m.TemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<FormModule>().WithMany().HasForeignKey(m => m.ExtendsModuleId).OnDelete(DeleteBehavior.Restrict);
            // jeden szablon rozszerza dany moduł najwyżej jednym własnym modułem
            entity.HasIndex(m => new { m.TemplateId, m.ExtendsModuleId })
                .IsUnique()
                .HasDatabaseName("IX_form_modules_extends")
                .HasFilter("\"ExtendsModuleId\" IS NOT NULL AND \"DeletedAt\" IS NULL");
            entity.HasQueryFilter(m => m.DeletedAt == null);
        });

        modelBuilder.Entity<FormField>(entity =>
        {
            entity.ToTable("form_fields", "forms");
            // enumy zapisane jako tekst, pilnowane przez CHECK
            entity.Property(f => f.Type).HasConversion<string>().HasMaxLength(20);
            entity.Property(f => f.MeasureBasis).HasConversion<string>().HasMaxLength(10);
            entity.Property(f => f.Label).IsRequired().HasMaxLength(200);
            entity.Property(f => f.HelperText).HasMaxLength(500);
            entity.Property(f => f.SpecName).HasMaxLength(200);
            entity.Property(f => f.Key).HasMaxLength(100);
            entity.Property(f => f.Min).HasPrecision(12, 3);
            entity.Property(f => f.Max).HasPrecision(12, 3);
            entity.HasOne<FormModule>().WithMany().HasForeignKey(f => f.ModuleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dictionary>().WithMany().HasForeignKey(f => f.DictionaryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Specification>().WithMany().HasForeignKey(f => f.SpecificationId).OnDelete(DeleteBehavior.Restrict);
            // trzy usterki powiązane z polem; Restrict = baza nie pozwoli fizycznie usunąć usterki użytej w formularzu
            entity.HasOne<DefectType>().WithMany().HasForeignKey(f => f.DefectBelowId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DefectType>().WithMany().HasForeignKey(f => f.DefectAboveId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DefectType>().WithMany().HasForeignKey(f => f.DefectMismatchId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
            {
                // progi usterek tylko dla Number, niezgodność z normą tylko dla List
                t.HasCheckConstraint("CK_form_fields_defect_thresholds", "(\"DefectBelowId\" IS NULL AND \"DefectAboveId\" IS NULL) OR \"Type\" = 'Number'");
                t.HasCheckConstraint("CK_form_fields_defect_mismatch", "\"DefectMismatchId\" IS NULL OR \"Type\" = 'List'");
                t.HasCheckConstraint("CK_form_fields_type", "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale', 'ProductInfo', 'Escalate', 'Supplier', 'Variety', 'DateCode', 'SampleSize', 'Pallet', 'Photos')");
                // blok systemowy nie ma zdjęć przy polu (od zdjęć jest blok Photos)
                t.HasCheckConstraint("CK_form_fields_system_photos", "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale') OR \"AllowPhotos\" = FALSE");
                t.HasCheckConstraint("CK_form_fields_measure_basis_values", "\"MeasureBasis\" IS NULL OR \"MeasureBasis\" IN ('Piece', 'Cu')");
                // liczba pomiarów: 1-100, a więcej niż jeden pomiar ma tylko pole Number
                t.HasCheckConstraint("CK_form_fields_measurement_count", "\"MeasurementCount\" BETWEEN 1 AND 100 AND (\"MeasurementCount\" = 1 OR \"Type\" = 'Number')");
                t.HasCheckConstraint("CK_form_fields_measure_basis", "\"MeasureBasis\" IS NULL OR \"Type\" = 'Number'");
                // słownik ma pole List i tylko ono
                t.HasCheckConstraint("CK_form_fields_dictionary", "(\"Type\" = 'List') = (\"DictionaryId\" IS NOT NULL)");
                // norma: tylko pole Number i tylko jednym ze sposobów (id albo nazwa)
                t.HasCheckConstraint("CK_form_fields_specification",
                    "(\"SpecificationId\" IS NULL AND \"SpecName\" IS NULL) OR (\"Type\" = 'Number' AND (\"SpecificationId\" IS NULL OR \"SpecName\" IS NULL))");
                // granice: Number min <= max, Scale tylko Max (2-10), reszta (także bloki systemowe) bez granic
                t.HasCheckConstraint("CK_form_fields_limits",
                    "(\"Type\" = 'Number' AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")) OR " +
                    "(\"Type\" = 'Scale' AND \"Min\" IS NULL AND \"Max\" BETWEEN 2 AND 10 AND \"Max\" = TRUNC(\"Max\")) OR " +
                    "(\"Type\" NOT IN ('Number', 'Scale') AND \"Min\" IS NULL AND \"Max\" IS NULL)");
            });
            entity.HasQueryFilter(f => f.DeletedAt == null);
        });

        modelBuilder.Entity<Inspection>(entity =>
        {
            entity.ToTable("inspections", "inspections");
            // enumy zapisane jako tekst, pilnowane przez CHECK
            entity.Property(i => i.Status).HasConversion<string>().HasMaxLength(10);
            entity.Property(i => i.Result).HasConversion<string>().HasMaxLength(10);
            entity.Property(i => i.PurchaseOrder).HasMaxLength(100);
            entity.Property(i => i.Comment).HasMaxLength(2000);
            entity.Property(i => i.FinishReason).HasMaxLength(200);
            entity.Property(i => i.SampleWeightPerCu).HasPrecision(10, 3);
            entity.Property(i => i.MissingRequired).HasColumnType("jsonb");
            entity.Property(i => i.TemplateSnapshot).HasColumnType("jsonb");
            // Restrict = baza nie pozwoli fizycznie usunąć produktu, typu inspekcji ani kontrolera z inspekcjami
            entity.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<InspectionType>().WithMany().HasForeignKey(i => i.InspectionTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(i => i.ControllerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(i => new { i.ProductId, i.StartedAt });
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_inspections_status", "\"Status\" IN ('Draft', 'Completed', 'Cancelled')");
                t.HasCheckConstraint("CK_inspections_result", "\"Result\" IS NULL OR \"Result\" IN ('Accepted', 'Rejected')");
                // wynik i data zakończenia są tylko przy zakończonej inspekcji
                t.HasCheckConstraint("CK_inspections_completed", "(\"Status\" = 'Completed') = (\"Result\" IS NOT NULL AND \"CompletedAt\" IS NOT NULL)");
            });
            entity.HasQueryFilter(i => i.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionAnswer>(entity =>
        {
            entity.ToTable("inspection_answers", "inspections");
            entity.Property(a => a.ValueText).HasMaxLength(2000);
            entity.HasOne<Inspection>().WithMany().HasForeignKey(a => a.InspectionId).OnDelete(DeleteBehavior.Restrict);
            // jedna odpowiedź na pole w inspekcji
            entity.HasIndex(a => new { a.InspectionId, a.FieldId }).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(a => a.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionMeasurement>(entity =>
        {
            entity.ToTable("inspection_measurements", "inspections");
            entity.Property(m => m.Value).HasPrecision(12, 3);
            entity.HasOne<InspectionAnswer>().WithMany().HasForeignKey(m => m.AnswerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(m => new { m.AnswerId, m.SeriesIndex }).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(m => m.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionRemark>(entity =>
        {
            entity.ToTable("inspection_remarks", "inspections");
            entity.Property(r => r.Mode).HasConversion<string>().HasMaxLength(20);
            entity.Property(r => r.RawValue).HasPrecision(12, 3);
            entity.HasOne<Inspection>().WithMany().HasForeignKey(r => r.InspectionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DefectType>().WithMany().HasForeignKey(r => r.DefectTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(t =>
                t.HasCheckConstraint("CK_inspection_remarks_mode", "\"Mode\" IN ('PieceCount', 'DirectWeight', 'WholeUnitCount', 'Presence')"));
            entity.HasQueryFilter(r => r.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionPallet>(entity =>
        {
            entity.ToTable("inspection_pallets", "inspections");
            entity.Property(p => p.PalletNumber).IsRequired().HasMaxLength(50);
            entity.HasOne<Inspection>().WithMany().HasForeignKey(p => p.InspectionId).OnDelete(DeleteBehavior.Restrict);
            // ta sama paleta tylko raz w inspekcji; indeks po numerze przyspiesza szukanie duplikatów
            entity.HasIndex(p => new { p.InspectionId, p.PalletNumber }).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.HasIndex(p => p.PalletNumber);
            entity.HasQueryFilter(p => p.DeletedAt == null);
        });

        modelBuilder.Entity<InspectionPhoto>(entity =>
        {
            entity.ToTable("inspection_photos", "inspections");
            // w bazie tylko klucze plików, same pliki leżą w magazynie (IFileStorage)
            entity.Property(p => p.FileKey).IsRequired().HasMaxLength(500);
            entity.Property(p => p.ThumbKey).IsRequired().HasMaxLength(500);
            entity.HasOne<Inspection>().WithMany().HasForeignKey(p => p.InspectionId).OnDelete(DeleteBehavior.Restrict);
            // uwagi są kasowane przy zapisie szkicu, więc zdjęcie nie może przez to zniknąć ani blokować kasowania
            entity.HasOne<InspectionRemark>().WithMany().HasForeignKey(p => p.RemarkId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(p => p.InspectionId);
            entity.HasQueryFilter(p => p.DeletedAt == null);
        });

        modelBuilder.Entity<FormModuleDefect>(entity =>
        {
            entity.ToTable("form_module_defects", "forms");
            entity.HasOne<FormModule>().WithMany().HasForeignKey(g => g.ModuleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DefectType>().WithMany().HasForeignKey(g => g.DefectTypeId).OnDelete(DeleteBehavior.Restrict);
            // ta sama usterka tylko raz w module (wśród nieusuniętych)
            entity.HasIndex(g => new { g.ModuleId, g.DefectTypeId })
                .IsUnique()
                .HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(g => g.DeletedAt == null);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", "identity");
            entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
            // e-mail jest unikalny także dla dezaktywowanych użytkowników; Identity porównuje go w wersji znormalizowanej (wielkie litery)
            entity.HasIndex(u => u.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(200);
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(200);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(200);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            entity.HasQueryFilter(u => u.DeletedAt == null);
        });

        // pomocnicze tabele, których wymaga biblioteka Identity (my z nich nie korzystamy); trzymamy je razem z users w schemacie identity
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims", "identity");
        modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins", "identity");
        modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens", "identity");
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        // User dziedziczy po IdentityUser, a nie po BaseEntity, więc jego daty ustawiamy osobno
        foreach (var entry in ChangeTracker.Entries<User>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}