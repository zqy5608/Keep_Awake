Set-StrictMode -Version Latest

function Resolve-KeepAwakeCli {
    if ($env:KEEPAWAKE_CLI -and (Test-Path -LiteralPath $env:KEEPAWAKE_CLI -PathType Leaf)) {
        return (Resolve-Path -LiteralPath $env:KEEPAWAKE_CLI).Path
    }

    $candidates = @(
        (Join-Path -Path $PSScriptRoot -ChildPath '..\..\KeepAwake.Cli.exe'),
        (Join-Path -Path $PSScriptRoot -ChildPath '..\KeepAwake.Cli.exe'),
        (Join-Path -Path $PSScriptRoot -ChildPath '..\..\cli\KeepAwake.Cli\bin\Release\net9.0-windows\KeepAwake.Cli.exe'),
        (Join-Path -Path $PSScriptRoot -ChildPath '..\..\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe')
    )

    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate -PathType Leaf) {
            return (Resolve-Path -LiteralPath $candidate).Path
        }
    }

    throw "KeepAwake.Cli.exe was not found. Build the CLI project or set KEEPAWAKE_CLI."
}

function Invoke-KeepAwakeCli {
    param(
        [Parameter(ValueFromRemainingArguments = $true)]
        [string[]] $Arguments
    )

    $cli = Resolve-KeepAwakeCli
    & $cli @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "KeepAwake.Cli exited with code $LASTEXITCODE."
    }
}

function Get-KeepAwakeStatus {
    Invoke-KeepAwakeCli status
}

function Stop-KeepAwake {
    Invoke-KeepAwakeCli stop
}

function Switch-KeepAwake {
    Invoke-KeepAwakeCli toggle
}

function Start-KeepAwake {
    [CmdletBinding(DefaultParameterSetName = 'Indefinite')]
    param(
        [Parameter(ParameterSetName = 'Duration', Mandatory = $true)]
        [string] $Duration,

        [Parameter(ParameterSetName = 'Until', Mandatory = $true)]
        [string] $Until,

        [Parameter(ParameterSetName = 'WhileProcess', Mandatory = $true)]
        [string] $WhileProcess,

        [Parameter(ParameterSetName = 'Indefinite')]
        [switch] $Indefinite
    )

    switch ($PSCmdlet.ParameterSetName) {
        'Duration' { Invoke-KeepAwakeCli start --duration $Duration }
        'Until' { Invoke-KeepAwakeCli start --until $Until }
        'WhileProcess' { Invoke-KeepAwakeCli start --while-process $WhileProcess }
        default { Invoke-KeepAwakeCli start indefinite }
    }
}

Export-ModuleMember -Function Get-KeepAwakeStatus, Start-KeepAwake, Stop-KeepAwake, Switch-KeepAwake
