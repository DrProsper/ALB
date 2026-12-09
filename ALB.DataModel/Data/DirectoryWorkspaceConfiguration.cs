namespace ALB.DataModel.Data;

internal static class DirectoryWorkspaceConfiguration
{
    public static void ConfigureDirectoryWorkspace(this ModelBuilder builder)
    {
        builder.Entity<DirectoryBusinessReference>(entity =>
        {
            entity.HasKey(x => new { x.Kind, x.LegacyId });
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ProjectDraft>(entity =>
        {
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<CompetitorMatrixCaption>().HasKey(x => new { x.Axis, x.Position });
        builder.Entity<DirectoryLookup>(entity =>
        {
            entity.HasIndex(x => new { x.Kind, x.LegacyId }).IsUnique();
            entity.HasIndex(x => new { x.Kind, x.Code });
        });
        builder.Entity<Client>(entity =>
        {
            entity.HasOne(x => x.Profile).WithMany().HasForeignKey(x => x.ProfileId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Ministry).WithMany().HasForeignKey(x => x.MinistryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ApplicationGroup).WithMany().HasForeignKey(x => x.ApplicationGroupId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ClientDocument>(entity =>
        {
            entity.HasIndex(x => x.LegacyId).IsUnique();
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<DirectoryEvent>(entity =>
        {
            entity.HasIndex(x => x.LegacyId).IsUnique();
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.ResponsibleId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ContactEvent>(entity =>
        {
            entity.HasKey(x => new { x.EventId, x.ContactId });
            entity.HasOne(x => x.Event).WithMany().OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Contact).WithMany(c => c.Events).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ContactEquipment>(entity =>
        {
            entity.HasIndex(x => x.LegacyId).IsUnique();
            entity.HasOne<Contact>().WithMany(c => c.Equipment).HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Equipment).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ClientCompetitorCell>(entity =>
        {
            entity.HasIndex(x => new { x.ClientId, x.Tab, x.Row, x.Column }).IsUnique();
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ClientSubscription>(entity =>
        {
            entity.HasIndex(x => new { x.ClientId, x.RecipientId, x.Kind }).IsUnique();
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<DirectoryNotification>(entity =>
        {
            // Повтор события обновляет только ещё открытое уведомление.
            entity.HasIndex(x => new { x.ClientId, x.RecipientId, x.Kind, x.SubjectId }).HasFilter("\"ClosedAt\" IS NULL").IsUnique();
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ClientReview>(entity =>
        {
            entity.HasIndex(x => x.ClientId).HasFilter("\"CompletedAt\" IS NULL").IsUnique();
            entity.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.RequestedById).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.CompletedById).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<ClientReviewAssignment>(entity =>
        {
            entity.HasIndex(x => new { x.ReviewId, x.RecipientId }).HasFilter("\"ClosedAt\" IS NULL").IsUnique();
            entity.HasOne<ClientReview>().WithMany().HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<DirectoryAuditEntry>(entity =>
        {
            entity.HasIndex(x => new { x.Table, x.EntityId, x.At });
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
