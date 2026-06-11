using System.Collections;

namespace WebApi.Test;
public class CultureInfoInlineDataTest : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        yield return new object[] { "en" };
        yield return new object[] { "pt-BR" };
        yield return new object[] { "es-ES" };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
