# BadCalc - Calculadora Mejorada

[![Quality Gate Status](http://localhost:9000/api/project_badges/measure?project=BadCalc_VeryBad&metric=alert_status)](http://localhost:9000/dashboard?id=BadCalc_VeryBad)

##  Descripción

Proyecto educativo que demuestra la transformación de código con anti-patrones a código limpio siguiendo buenas prácticas de programación.

### Características:
-  Calculadora con operaciones básicas (suma, resta, multiplicación, división)
-  Operaciones avanzadas (potencia, módulo, raíz cuadrada)
-  Historial de operaciones
-  Manejo robusto de errores
-  Arquitectura limpia y separación de responsabilidades

##  Requisitos

- .NET 7.0 o superior
- SonarQube (opcional, para análisis de calidad de código)

##  Instalación

```bash
# Clonar el repositorio
git clone <tu-repo-url>
cd LaMalaCalculadora

# Restaurar dependencias
dotnet restore

# Compilar el proyecto
dotnet build
```

##  Ejecución

```bash
dotnet run --project BadCalc_VeryBad.csproj
```

##  Tests

El proyecto incluye 86 tests unitarios con cobertura del 86.3%

```bash
# Ejecutar tests
cd Tests
dotnet test

# Ejecutar tests con coverage
dotnet-coverage collect "dotnet test" -f xml -o "coverage.xml"

# Generar reporte HTML de coverage
reportgenerator -reports:"coverage.xml" -targetdir:"CoverageReport" -reporttypes:Html
```

##  Métricas de Calidad

- **Cobertura de código**: 86.3% (líneas), 90.9% (branches)
- **Quality Gate**: PASSED 
- **Issues**: 0
- **Code Smells**: 0 críticos
- **Duplicaciones**: 0%
- **Security Hotspots**: 0

##  Estructura del Proyecto

```
LaMalaCalculadora/
 Program.cs              # Código principal refactorizado
 BadCalc_VeryBad.csproj  # Configuración del proyecto
 Tests/                  # Tests unitarios
    CalculatorTests.cs
    CalculatorStateTests.cs
    ProgramMethodsTests.cs
    ProgramUITests.cs
 README.md
```

##  Análisis con SonarQube

```bash
# Iniciar análisis
dotnet sonarscanner begin /k:"BadCalc_VeryBad" /d:sonar.host.url="http://localhost:9000" /d:sonar.token="<tu-token>" /d:sonar.cs.vscoveragexml.reportsPaths="coverage.xml"

# Compilar
dotnet build

# Finalizar análisis
dotnet sonarscanner end /d:sonar.token="<tu-token>"
```

##  Propósito Educativo

Este proyecto fue creado con fines educativos para demostrar:
- Refactorización de código legacy
- Aplicación de principios SOLID
- Buenas prácticas de testing
- Integración con herramientas de calidad de código

##  Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

##  Autor

Proyecto educativo para demostración de buenas prácticas de desarrollo.
