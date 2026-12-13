# IGU

Cada solución tiene una carpeta con su mismo nombre. El archivo `.sln` se
encuentra en esa carpeta y cada proyecto ocupa una subcarpeta:

```text
igu/
├── PrimeraSesion/
│   ├── PrimeraSesion.sln
│   ├── ConsoleApp1/
│   └── WpfApp1/
├── SegundaSesion/
│   ├── SegundaSesion.sln
│   └── WpfApp1/
├── Tercera Sesion/
│   ├── Tercera Sesion.sln
│   ├── GridRaton/
│   └── GridTeclado/
├── delegados_eventos/
│   ├── delegados_eventos.sln
│   ├── delegados_eventos/
│   ├── delegados_eventos2/
│   └── delegados_eventos3/
├── figuras-animacion/
│   ├── figuras-animacion.sln
│   └── figuras-animacion1/
└── probando-delegados/
    ├── probando-delegados.sln
    ├── probando-delegados/
    ├── probando-delegados-v2/
    └── delegados-eventos-wpf/
```

Para trabajar con una solución, abre su archivo `.sln` en Visual Studio.
Las rutas de los proyectos son relativas a su solución y todos están dentro
del repositorio.

Al añadir una solución, utiliza el mismo patrón: `Nombre/Nombre.sln` y
`Nombre/Proyecto/Proyecto.csproj`.
