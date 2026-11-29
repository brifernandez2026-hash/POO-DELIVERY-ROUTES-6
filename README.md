# Delivery Routes

## Taller 6 - Archivos Planos y Grafos

### Descripcion

Este proyecto consiste en desarrollar un planificador
de rutas para un domiciliario encargado de recoger
y entregar 30 paquetes en diferentes puntos de una ciudad.

El programa fue desarrollado en C# con .NET 10,
utilizando grafos dirigidos y ponderados.

## Caracteristicas

- 100 ubicaciones.
- 142 calles.
- 112 calles de doble sentido.
- 30 calles de un solo sentido.
- 30 paquetes y 60 tareas.
- Lectura y validacion de archivos planos.
- Algoritmo de Dijkstra con PriorityQueue.
- Optimizacion de rutas.
- Exportacion del recorrido a route.txt.

## Estrategia utilizada

Primero se representa el mapa mediante un grafo
dirigido con una lista de adyacencia.

Se utiliza Dijkstra para calcular las distancias
minimas entre las ubicaciones necesarias.

Para construir una primera ruta se utiliza la
estrategia del vecino mas cercano.

Despues se mejora el recorrido mediante la insercion
y reubicacion de paquetes y paradas. Se realizan
1000 reinicios utilizando una semilla fija de 2026
para obtener resultados reproducibles.

No se prueban todas las combinaciones posibles
porque la cantidad de ordenes para las 60 tareas
es demasiado grande.

Finalmente, se verifica que todos los paquetes
se recojan antes de ser entregados y que la
distancia total coincida con los tramos recorridos.

## Estructura del proyecto

- Edge.cs: representa las conexiones.
- Graph.cs: representa el grafo.
- CityFile.cs: carga y valida el mapa.
- Package.cs: representa los paquetes.
- PackageFile.cs: carga y valida los paquetes.
- ShortestPaths.cs: implementa Dijkstra.
- Stop.cs: representa las tareas.
- RoutePlanner.cs: construye y optimiza la ruta.
- RoutePrinter.cs: muestra y exporta los resultados.
- Program.cs: ejecuta la aplicacion.

## Instrucciones de ejecucion

Compilar:

    dotnet build

Ejecutar el ejemplo pequeno:

    dotnet run -- city_mini.txt packages_mini.txt A

Ejecutar el caso completo:

    dotnet run -- city.txt packages.txt D

## Resultados obtenidos

| Resultado | Ejemplo pequeno | Caso completo |
|---|---:|---:|
| Paquetes | 3 | 30 |
| Tareas completadas | 6 | 60 |
| Ruta inicial | 2.64 km | 40.52 km |
| Ruta optimizada | 2.44 km | 30.38 km |
| Distancia ahorrada | 0.20 km | 10.14 km |
| Validacion | Correcta | Correcta |

## Conclusion

La estrategia implementada permitio reducir
el recorrido inicial del caso completo en
aproximadamente un 25%.

El resultado del ejemplo pequeno coincide con
la solucion esperada por el profesor y el caso
completo cumple con el rango de mayor calidad
establecido en el taller.

## Salida del ejemplo pequeno
text

====================================
         DELIVERY ROUTES
====================================
Posicion inicial: A
Paquetes: 3 | Ubicaciones: 7 | Calles: 7 (1 de un solo sentido)

1. Ir de A a E (550 m): recoger paquete 2.
   Camino: A -> B -> E
2. Ir de E a C (350 m): recoger paquete 1.
   Camino: E -> B -> C
3. Ir de C a D (200 m): entregar paquete 2.
   Camino: C -> D
4. Ir de D a G (520 m): entregar paquete 1; recoger paquete 3.
   Camino: D -> F -> G
5. Ir de G a A (820 m): entregar paquete 3.
   Camino: G -> F -> E -> B -> A

====================================
          RESULTADOS FINALES
====================================
Todos los paquetes fueron recogidos y entregados.
Validacion: satisfactoria.
Tareas completadas: 6
Ruta inicial: 2.64 km
Recorrido total: 2.44 km
Distancia ahorrada: 0.20 km
Tiempo de ejecucion: 0.061 s
Ruta exportada a route.txt
====================================


## Salida del caso completo
text

====================================
         DELIVERY ROUTES
====================================
Posicion inicial: D
Paquetes: 30 | Ubicaciones: 100 | Calles: 142 (30 de un solo sentido)

1. En D: recoger paquete 18.
2. Ir de D a AJ (1660 m): recoger paquete 23; recoger paquete 26.
   Camino: D -> BT -> P -> CB -> AD -> AR -> BB -> AJ
3. Ir de AJ a BB (400 m): recoger paquete 16.
   Camino: AJ -> BB
4. Ir de BB a AR (150 m): recoger paquete 20.
   Camino: BB -> AR
5. Ir de AR a BE (1110 m): recoger paquete 7.
   Camino: AR -> AD -> CB -> P -> BT -> BE
6. Ir de BE a X (490 m): recoger paquete 12.
   Camino: BE -> E -> X
7. Ir de X a BU (560 m): recoger paquete 8; recoger paquete 28.
   Camino: X -> B -> BU
8. Ir de BU a CN (430 m): recoger paquete 1; recoger paquete 2; recoger paquete 3.
   Camino: BU -> CN
9. Ir de CN a AM (780 m): recoger paquete 30.
   Camino: CN -> BU -> AM
10. Ir de AM a AQ (440 m): recoger paquete 9.
   Camino: AM -> AK -> AX -> AQ
11. Ir de AQ a BS (250 m): recoger paquete 25.
   Camino: AQ -> BS
12. Ir de BS a CS (310 m): recoger paquete 19.
   Camino: BS -> CS
13. Ir de CS a CR (830 m): entregar paquete 20.
   Camino: CS -> BS -> CT -> CR
14. Ir de CR a CH (680 m): recoger paquete 10.
   Camino: CR -> BO -> CJ -> CH
15. Ir de CH a CU (1050 m): recoger paquete 15.
   Camino: CH -> CJ -> CV -> BX -> CU
16. Ir de CU a CV (360 m): entregar paquete 28.
   Camino: CU -> CV
17. Ir de CV a M (700 m): entregar paquete 1.
   Camino: CV -> W -> CM -> M
18. Ir de M a AE (430 m): entregar paquete 26.
   Camino: M -> CM -> AE
19. Ir de AE a AP (370 m): recoger paquete 5.
   Camino: AE -> AP
20. Ir de AP a AB (1760 m): recoger paquete 4.
   Camino: AP -> AM -> AK -> AX -> F -> BV -> AB
21. Ir de AB a BV (470 m): entregar paquete 19.
   Camino: AB -> BV
22. Ir de BV a AX (630 m): recoger paquete 17.
   Camino: BV -> F -> AX
23. Ir de AX a BW (1260 m): entregar paquete 30.
   Camino: AX -> S -> K -> N -> BW
24. Ir de BW a CL (270 m): recoger paquete 14.
   Camino: BW -> CL
25. Ir de CL a R (360 m): recoger paquete 6; recoger paquete 21.
   Camino: CL -> R
26. Ir de R a BN (810 m): entregar paquete 7.
   Camino: R -> CL -> BN
27. Ir de BN a AO (1300 m): entregar paquete 3; recoger paquete 11.
   Camino: BN -> Y -> AV -> CG -> AI -> AO
28. Ir de AO a AI (170 m): recoger paquete 24.
   Camino: AO -> AI
29. Ir de AI a BM (550 m): entregar paquete 2; entregar paquete 10.
   Camino: AI -> AS -> BM
30. Ir de BM a BI (1750 m): recoger paquete 13.
   Camino: BM -> AS -> BH -> BL -> CO -> BI
31. Ir de BI a BY (990 m): entregar paquete 16.
   Camino: BI -> CO -> AZ -> V -> O -> BY
32. Ir de BY a Q (390 m): recoger paquete 22; recoger paquete 29.
   Camino: BY -> Q
33. Ir de Q a AA (1450 m): entregar paquete 12.
   Camino: Q -> BJ -> CI -> Z -> AA
34. Ir de AA a AC (900 m): entregar paquete 17.
   Camino: AA -> Z -> CI -> AC
35. Ir de AC a CD (130 m): entregar paquete 25.
   Camino: AC -> CD
36. Ir de CD a BF (710 m): entregar paquete 18; entregar paquete 23.
   Camino: CD -> BA -> AG -> BF
37. Ir de BF a AP (760 m): entregar paquete 11; entregar paquete 22.
   Camino: BF -> X -> B -> AP
38. Ir de AP a AT (350 m): entregar paquete 14; entregar paquete 15; recoger paquete 27.
   Camino: AP -> AT
39. Ir de AT a AQ (200 m): entregar paquete 6.
   Camino: AT -> AQ
40. Ir de AQ a CT (350 m): entregar paquete 4.
   Camino: AQ -> BS -> CT
41. Ir de CT a T (1420 m): entregar paquete 24; entregar paquete 27.
   Camino: CT -> BK -> CV -> W -> CF -> T
42. Ir de T a BE (440 m): entregar paquete 21.
   Camino: T -> BE
43. Ir de BE a CP (460 m): entregar paquete 9.
   Camino: BE -> BT -> CP
44. Ir de CP a AD (670 m): entregar paquete 5; entregar paquete 13.
   Camino: CP -> BT -> P -> CB -> AD
45. Ir de AD a AR (280 m): entregar paquete 8.
   Camino: AD -> AR
46. Ir de AR a AJ (550 m): entregar paquete 29.
   Camino: AR -> BB -> AJ

====================================
          RESULTADOS FINALES
====================================
Todos los paquetes fueron recogidos y entregados.
Validacion: satisfactoria.
Tareas completadas: 60
Ruta inicial: 40.52 km
Recorrido total: 30.38 km
Distancia ahorrada: 10.14 km
Tiempo de ejecucion: 4.300 s
Ruta exportada a route.txt
====================================

