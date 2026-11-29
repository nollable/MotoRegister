namespace MotoRegister.Importer.Import;

public record ImportResult(int Created, int Linked, int Updated, int Unchanged, int Skipped = 0);
