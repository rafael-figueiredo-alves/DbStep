namespace DbStep.Core.Scripts;

public enum StatusDoScript
{
    /// <summary>Está na pasta e não está no banco. Será aplicado.</summary>
    Pendente,

    /// <summary>Aplicado, com checksum igual ao do arquivo.</summary>
    Aplicado,

    /// <summary>Aplicado, mas o arquivo mudou depois. Bloqueia.</summary>
    Alterado,

    /// <summary>Registrado como falhou. Bloqueia até correção manual.</summary>
    Falhou,

    /// <summary>Registrado como em execução. Bloqueia até verificação.</summary>
    EmExecucao,

    /// <summary>Aplicado no banco, mas sem arquivo na pasta. Bloqueia.</summary>
    Ausente,

    /// <summary>Novo, com número menor que o último aplicado. Bloqueia.</summary>
    Retroativo
}