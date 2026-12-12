using System.Security.Cryptography;
using DbStep.Core.Scripts;

namespace DbStep.Core.Tests.Scripts;

public class ChecksumDeScriptTests
{
    [Theory]
    [InlineData("", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
    [InlineData("abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    public void Produz_o_valor_conhecido_do_sha256(string conteudo, string esperado)
    {
        Assert.Equal(esperado, ChecksumDeScript.Calcular(conteudo));
    }

    [Fact]
    public void Devolve_64_caracteres_hexadecimais_minusculos()
    {
        var checksum = ChecksumDeScript.Calcular("create table clientes (id int);");

        Assert.Matches(@"^[0-9a-f]{64}\z", checksum);
    }

    [Fact]
    public void Trata_CRLF_e_LF_como_iguais()
    {
        var esperado = Sha256Hex("a\nb\n"u8);

        Assert.Equal(esperado, ChecksumDeScript.Calcular("a\r\nb\r\n"));
        Assert.Equal(esperado, ChecksumDeScript.Calcular("a\nb\n"));
    }

    [Fact]
    public void Nao_converte_CR_isolado()
    {
        Assert.Equal(Sha256Hex("a\rb"u8), ChecksumDeScript.Calcular("a\rb"));
    }

    [Fact]
    public void Ignora_o_BOM_no_inicio_do_texto()
    {
        Assert.Equal(Sha256Hex("abc"u8), ChecksumDeScript.Calcular("\uFEFFabc"));
    }

    [Fact]
    public void Codifica_o_texto_em_UTF8()
    {
        // "ação" em UTF-8: a, ç (C3 A7), ã (C3 A3), o
        ReadOnlySpan<byte> bytesEsperados = [0x61, 0xC3, 0xA7, 0xC3, 0xA3, 0x6F];

        Assert.Equal(Sha256Hex(bytesEsperados), ChecksumDeScript.Calcular("a\u00E7\u00E3o"));
    }

    [Fact]
    public void Considera_a_quebra_de_linha_final()
    {
        var semQuebra = ChecksumDeScript.Calcular("select 1;");
        var comQuebra = ChecksumDeScript.Calcular("select 1;\n");

        Assert.Equal(Sha256Hex("select 1;\n"u8), comQuebra);
        Assert.NotEqual(semQuebra, comQuebra);
    }

    [Fact]
    public void Rejeita_conteudo_nulo()
    {
        Assert.Throws<ArgumentNullException>(() => ChecksumDeScript.Calcular(null!));
    }

    // Referência independente da implementação: calcula o SHA-256 direto dos bytes.
    private static string Sha256Hex(ReadOnlySpan<byte> bytes) =>
        Convert.ToHexStringLower(SHA256.HashData(bytes));
}