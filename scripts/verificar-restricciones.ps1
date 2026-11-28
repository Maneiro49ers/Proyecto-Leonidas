# Verifica las restricciones técnicas de la especificación (sección 2) sobre un proyecto:
#   - Sin colecciones del framework (System.Collections.*, List<>, Stack<>, Queue<>, ...).
#   - Sin LINQ (System.Linq trabaja sobre IEnumerable<T> de System.Collections.Generic).
#   - Sin paquetes NuGet (<PackageReference> en el .csproj).
# Imprime los errores en formato MSBuild (archivo(línea): error LEOxxx: ...) para que Visual Studio
# y `dotnet build` los muestren como errores navegables. Sale con código 1 si encuentra alguno.
param(
    [Parameter(Mandatory = $true)][string]$Ruta
)

$reglas = @(
    @{ Codigo = 'LEO001'; Patron = '\bSystem\.Collections\b';                                   Mensaje = 'Prohibido usar System.Collections / Generic / Concurrent: usa los TDA de Compartido/Estructuras.' },
    @{ Codigo = 'LEO002'; Patron = '\b(List|Stack|Queue|LinkedList|Dictionary|HashSet|SortedList|SortedSet|IEnumerable|IList|ICollection|IReadOnlyList)\s*<'; Mensaje = 'Colección genérica del framework prohibida: usa Bicola<T>, PilaConBicola<T> o ColaConBicola<T>.' },
    @{ Codigo = 'LEO003'; Patron = '\b(ArrayList|Hashtable)\b';                                  Mensaje = 'Colección no genérica del framework prohibida.' },
    @{ Codigo = 'LEO004'; Patron = '\bSystem\.Linq\b|\.(ToList|Where|Select|OrderBy)\s*\('; Mensaje = 'LINQ prohibido: recorre las estructuras propias.' }
)

$errores = 0
$archivos = Get-ChildItem -Path $Ruta -Recurse -Filter *.cs -File |
    Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' }

foreach ($archivo in $archivos) {
    # Islas (ARQUITECTURA.md): un módulo no usa otro módulo; Compartido no usa ningún módulo.
    $moduloPropio = $null
    if ($archivo.FullName -match '\\Modulos\\([^\\]+)\\') { $moduloPropio = $Matches[1] }
    $esCompartido = $archivo.FullName -match '\\Compartido\\'

    $numero = 0
    foreach ($linea in [System.IO.File]::ReadLines($archivo.FullName)) {
        $numero++
        $codigo = $linea.Trim()
        if ($codigo.StartsWith('//') -or $codigo.StartsWith('*') -or $codigo.StartsWith('/*')) { continue }
        # Quita el comentario de fin de línea y los literales de texto antes de buscar.
        $codigo = ($codigo -replace '"(\\.|[^"\\])*"', '""') -replace '//.*$', ''
        foreach ($regla in $reglas) {
            if ($codigo -cmatch $regla.Patron) {
                Write-Output ("{0}({1}): error {2}: {3}" -f $archivo.FullName, $numero, $regla.Codigo, $regla.Mensaje)
                $errores++
            }
        }
        if ($codigo -match '\bLeonida\.App\.Modulos\.(\w+)') {
            $otro = $Matches[1]
            if ($esCompartido) {
                Write-Output ("{0}({1}): error LEO007: Compartido no puede depender del módulo {2}." -f $archivo.FullName, $numero, $otro)
                $errores++
            } elseif ($moduloPropio -and $otro -ne $moduloPropio) {
                Write-Output ("{0}({1}): error LEO006: El módulo {2} no puede usar el módulo {3}; sube lo común a Compartido/." -f $archivo.FullName, $numero, $moduloPropio, $otro)
                $errores++
            }
        }
    }
}

foreach ($proyecto in Get-ChildItem -Path $Ruta -Filter *.csproj -File) {
    $numero = 0
    foreach ($linea in [System.IO.File]::ReadLines($proyecto.FullName)) {
        $numero++
        if ($linea -match '<PackageReference\b') {
            Write-Output ("{0}({1}): error LEO005: Paquetes NuGet prohibidos (restricción 3)." -f $proyecto.FullName, $numero)
            $errores++
        }
    }
}

if ($errores -gt 0) { exit 1 }
exit 0
