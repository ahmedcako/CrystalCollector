$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$source=Join-Path $project 'Builds/WebGL'
$destination=Join-Path $project 'Builds/WebGL-Hosting'
if(-not (Test-Path (Join-Path $source 'index.html'))){throw 'Build WebGL first.'}
if(Test-Path $destination){throw 'Builds/WebGL-Hosting already exists. Move it before preparing another build.'}
[void][System.IO.Directory]::CreateDirectory($destination)
Get-ChildItem -LiteralPath $source -Recurse -File | ForEach-Object {
    $relative=$_.FullName.Substring($source.Length+1)
    $target=Join-Path $destination $relative
    if($_.Extension -eq '.gz'){$target=$target.Substring(0,$target.Length-3)}
    [void][System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($target))
    if($_.Extension -eq '.gz'){
        $input=[System.IO.File]::OpenRead($_.FullName)
        $gzip=[System.IO.Compression.GZipStream]::new($input,[System.IO.Compression.CompressionMode]::Decompress)
        $output=[System.IO.File]::Create($target)
        try {$gzip.CopyTo($output)} finally {$output.Dispose();$gzip.Dispose();$input.Dispose()}
    } else {[System.IO.File]::Copy($_.FullName,$target)}
}
$index=Join-Path $destination 'index.html'
$html=[System.IO.File]::ReadAllText($index).Replace('WebGL.data.gz','WebGL.data').Replace('WebGL.framework.js.gz','WebGL.framework.js').Replace('WebGL.wasm.gz','WebGL.wasm')
[System.IO.File]::WriteAllText($index,$html,[System.Text.UTF8Encoding]::new($false))
[System.IO.File]::WriteAllText((Join-Path $destination '.nojekyll'),'')
Write-Host "Prepared $destination"
