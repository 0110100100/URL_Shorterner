public class ShortCodeGenerator
{
    // guid гарантирует случайность без обращения к БД,
    // что важно при высокой нагрузке, не нужен SELECT перед каждой вставкой
    public string Generate()
    {
        var bytes = Guid.NewGuid().ToByteArray();
        return Convert.ToBase64String(bytes)
            .Replace("/", "_")
            .Replace("+", "-")
            .Substring(0, 8);
    }
}