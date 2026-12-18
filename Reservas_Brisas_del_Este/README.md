# Hotel Brisas del Este - Reservas

## Estudiante
- **Nombre:** Set Daniel Sanchez
- **Matrícula:** 2026-1508

## Descripción del programa
Aplicación con Windows Forms para registrar las reservas del Hotel Brisas del Este. 
Captura los datos del huésped y de la reserva, valida la información con ErrorProvider, 
calcula el importe, el ITBIS y el total, y lleva un contador de reservas y un acumulado de 
ingresos que se conservan mientras el programa está abierto.

## Datos de entrada
- Huésped (solo letras y espacios).
- Teléfono (10 dígitos, se permiten guiones).
- Habitación (número entre 101 y 120).
- Tipo de habitación: Sencilla (RD$ 2,000), Doble (RD$ 3,200) o Suite (RD$ 5,500) por noche.
- Noches (entero entre 1 y 30).

## Proceso
1. Se validan todos los campos. Si alguno es inválido, se muestra el error en el ErrorProvider y un mensaje de error.
2. Si la estadía es de más de 15 noches, se muestra una advertencia que requiere confirmación.
3. Importe = tarifa por noche x noches. Si son 5 noches o más, se aplica un 10 % de descuento.
4. ITBIS = 18 % del importe.
5. Total = importe + ITBIS.
6. Se actualizan el contador de reservas y el acumulado de ingresos, y se desactiva el botón Registrar.
7. El botón Nueva reserva limpia los campos sin borrar los acumulados. El botón Salir pide confirmación antes de cerrar.

## Salida
- Importe, ITBIS y total de la reserva, con dos decimales.
- Cantidad de reservas registradas e ingresos acumulados.
- Mensaje de información con la habitación y el total.
- Mensajes de error y de advertencia cuando corresponde.

## Capturas

### Registro 1: habitación 101, Sencilla, 2 noches
![Registro 1](Reservas_Brisas_del_Este/Capturas/Registro_1.png)

### Resultado del registro 1
![Resultado del registro 1](Reservas_Brisas_del_Este/Capturas/Resultado_del_registro_1.png)

### Registro 2: habitación 105, Doble, 5 noches
![Registro 2](Reservas_Brisas_del_Este/Capturas/Registro_2.png)

### Resultado del registro 2
![Resultado del registro 2](Reservas_Brisas_del_Este/Capturas/Resultado_del_registro_2.png)