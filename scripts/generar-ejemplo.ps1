# Genera datos/transmisiones-ejemplo.txt: un expediente de prueba con el formato (Id)[Canal]<OPERACION>{Payload}.
# Trae imágenes PNG reales, un WAV corto, textos invertidos, señuelos DESTRUIR y un jammer INVERTIR,
# repartidos en los 3 canales, para probar las 6 fases sin el archivo oficial.
# Uso (desde la raíz del repo): powershell -ExecutionPolicy Bypass -File scripts/generar-ejemplo.ps1
param(
    [string]$Salida = (Join-Path $PSScriptRoot '..\datos\transmisiones-ejemplo.txt')
)

Add-Type -AssemblyName System.Drawing

function Nueva-Imagen([string]$titulo, [System.Drawing.Color]$color) {
    $bmp = New-Object System.Drawing.Bitmap 480, 270
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.TextRenderingHint = 'AntiAlias'
    $g.Clear([System.Drawing.Color]::FromArgb(18, 22, 28))
    $pincel = New-Object System.Drawing.SolidBrush $color
    $g.FillRectangle($pincel, 0, 0, 480, 12)
    $g.FillEllipse($pincel, 380, 170, 70, 70)
    $fuente = New-Object System.Drawing.Font 'Segoe UI Semibold', 28
    $g.DrawString($titulo, $fuente, $pincel, 30, 100)
    $chica = New-Object System.Drawing.Font 'Consolas', 11
    $g.DrawString('CLASIFICADO // CIBERINTELIGENCIA 2026', $chica, [System.Drawing.Brushes]::Gray, 30, 230)
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    return [Convert]::ToBase64String($ms.ToArray())
}

function Nuevo-Audio {
    # WAV PCM 8 kHz, 8 bits, mono: dos notas suaves alternadas, 2 segundos (se reproduce en bucle).
    $frecuencia = 8000; $segundos = 2
    $muestras = $frecuencia * $segundos
    $datos = New-Object byte[] $muestras
    for ($i = 0; $i -lt $muestras; $i++) {
        $nota = if ([math]::Floor($i / ($frecuencia / 2)) % 2 -eq 0) { 330 } else { 392 }
        $datos[$i] = [byte](128 + 20 * [math]::Sin(2 * [math]::PI * $nota * $i / $frecuencia))
    }
    $ms = New-Object System.IO.MemoryStream
    $w = New-Object System.IO.BinaryWriter $ms
    $w.Write([Text.Encoding]::ASCII.GetBytes('RIFF')); $w.Write([int](36 + $muestras))
    $w.Write([Text.Encoding]::ASCII.GetBytes('WAVEfmt ')); $w.Write([int]16)
    $w.Write([int16]1); $w.Write([int16]1); $w.Write([int]$frecuencia); $w.Write([int]$frecuencia)
    $w.Write([int16]1); $w.Write([int16]8)
    $w.Write([Text.Encoding]::ASCII.GetBytes('data')); $w.Write([int]$muestras); $w.Write($datos)
    $w.Flush()
    return [Convert]::ToBase64String($ms.ToArray())
}

function Invertir([string]$texto) {
    $c = $texto.ToCharArray(); [array]::Reverse($c); return -join $c
}

$img1 = Nueva-Imagen 'OPERACIÓN LEONIDA' ([System.Drawing.Color]::FromArgb(34, 197, 94))
$img2 = Nueva-Imagen 'OBJETIVO: PUERTO SUR' ([System.Drawing.Color]::FromArgb(56, 189, 248))
$img3 = Nueva-Imagen 'FASE FINAL' ([System.Drawing.Color]::FromArgb(234, 179, 8))
$audio = Nuevo-Audio

$t1 = Invertir 'Página 1: la transmisión fue interceptada a las 03:14.'
$t2 = Invertir 'Página 2: el emisor usa tres canales (1, 2 y 3) para ocultarse :)'
$t3 = Invertir 'Página 3: los paquetes señuelo deben destruirse.'
$t4 = Invertir 'Página 4: un jammer invirtió el orden de lo recibido {ver nota}.'
$t5 = Invertir 'Página 5: fin del expediente. Destruir tras leer.'

# Orden pensado para el Round-Robin (1 -> 2 -> 3): el despacho saca T2, T1, IMG1, AUDIO, D, INVERTIR, ...
# El jammer invierte ese primer lote y colaGuardado queda AUDIO, IMG1, T1, T2, IMG2, T3, T4, IMG3, T5:
# las 5 páginas en orden, con la imagen vigente correcta en cada una.
$lineas = @(
    ('(101)[1]<TEXTO>{' + $t2 + '}')
    ('(102)[2]<TEXTO>{' + $t1 + '}')
    ('(103)[3]<IMAGEN>{' + $img1 + '}')
    ('(104)[1]<AUDIO>{' + $audio + '}')
    '(105)[2]<DESTRUIR>{SEÑUELO-ALFA}'
    '(106)[3]<INVERTIR>{}'
    ('(107)[1]<IMAGEN>{' + $img2 + '}')
    ('(108)[2]<TEXTO>{' + $t3 + '}')
    '(109)[3]<DESTRUIR>{SEÑUELO-BETA}'
    ('(110)[1]<TEXTO>{' + $t4 + '}')
    ('(111)[2]<IMAGEN>{' + $img3 + '}')
    '(112)[3]<DESTRUIR>{SEÑUELO-GAMMA}'
    ('(113)[1]<TEXTO>{' + $t5 + '}')
)

$carpeta = Split-Path $Salida -Parent
if (-not (Test-Path $carpeta)) { New-Item -ItemType Directory -Path $carpeta | Out-Null }
[IO.File]::WriteAllText([IO.Path]::GetFullPath($Salida), ($lineas -join "`r`n") + "`r`n", (New-Object Text.UTF8Encoding $false))
Write-Output "Generado: $([IO.Path]::GetFullPath($Salida)) ($($lineas.Count) líneas)"
