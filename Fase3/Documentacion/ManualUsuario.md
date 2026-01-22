# Manual de Usuario

Al iniciar la aplicación se motrará la ventana del login:
![Ventana](./img/image.png)

Acá tendrá que ingresar sus credenciales para poder ingresar a la aplicación. Una vez ingresadas y validar que son correctas, se mostrará un menu en el cual se ingresará a la ventana que desee.
![Ventana](./img/image1.png)

La aplicación dispone de las siguientes funcionalidades:

## Ventana de Administrador

### Cargas masivas

La funcionalidad de este apartado es la de ingresar los archivos con extensión .JSON los cules alimentarán a la aplicación. Acá se dispone de 4 posibles entradas, las cuales equivalen a 4 diferentes tipos de datos. Dependiendo el tipo de dato que se desee ingresar se almacenará en su estructura de datos correspondiente.
![Ventana](./img/image2.png)

#### Gestión de usuarios

El sistema permite gestionar los usuarios existentes, para ello se ingresa a la ventana establecida y se mostrarán campos vacios, el único que se puede llenar es el del Id, pues en base a este se puede realizar alguna de las siguientes acciones:

#### Ingresar Usuarios

Se mostrarán una serie de campos que se deben llenar con la informaciòn del usuario que se desea agregar. Una vez finalizado se hace click en guardar para almacenar la informaciòn proporcionada.
![Ventana](./img/image4.png).

#### Mostrar Usuarios

En este apartado se pedirà que se ingrese el id del usuario que se desea visualizar su información. Una vez ingresado se debe hacer click en el botón de Buscar  el sistema mostrará la información del mismo.
![Ventana](./img/image5.png).

#### Ver Repuestos

![Ventana](./img/image6.png).
El sistema permite mostrar la información de los repuestos en 3 difrentes ordenes:

##### PREORDER

Acá se muestran los repuestos en un recorrido PreOrder, como se puede observar, se realiza en base al Id del repuesto.
![Ventana](./img/image7.png).

##### INORDEN

Acá se muestran los repuestos en un recorrido InOrder, como se puede observar, se realiza en base al Id del repuesto.
![Ventana](./img/image8.png).

##### POSTORDEN

Acá se muestran los repuestos en un recorrido PostOrder, como se puede observar, se realiza en base al Id del repuesto.
![Ventana](./img/image9.png).

#### Agregar Servicio

En esta ventan se muestra una serie de campos que se deben de llenar con la información del servicio que se desea agregar, una vez finalizado se hace click en el botón de agregar servicio. Esto realiza 2 acciones en simultaneo, la primera es generar el servicio y la segunda, generar la factura asociada al servicio.
![Ventana](./img/image10.png).

### Control de Logueo

En esta ventana el administrador dispone de la informaciòn de inicio y cierre de sesiòn de los usuarios. Se presenta en formato JSON y se agrega el usuario que inició sesión y la hora de entrada y salida.
![Ventana](./img/image11.png).

### Reportes

Al terminar de hacer todas las funciones necesarias en nuestra aplicación se nos provee un apartado en donde podremos visualizar graficamente la información de las funcionalidades realizadas. Acá se nos despliega un menú en donde seleccionaremos el botón del reporte que se quiera visualizar.
![Ventana](./img/image12.png).

Por ejemplo si se desea visualizar el árbol de relación entre vehiculos y servicios, se mostrará la siguiente ventana:
![Ventana](./img/image13.png).

### Generar Backup

Este apartado creará una copia de las estructuras cargas hasta ese momento, para ello generará el archivo correspondiente a la estructura en texto plano (.txt) y posteriromente lo comprime en un archivo de extensión .edd. Esto con la finalidad de preservar la información en la manera más eficiente y segura posible

### Cargar Backup

Para cargar el Backup, primero es necesario generarlo, y luego se preciona el botón de cargar Backup para que se vuelvan a generar las estructuras con la información necesaria.
![Ventana](./img/image14.png)

## Ventana de Usuario

Una vez verificadas las credenciales para poder ingresar a la aplicación, se mostrará un menu en el cual se ingresará a la ventana que desee.
![Ventana](./img/image15.png)

### Visualización de vehículos

El usuario tiene la opción de visualizar todos los vehiculos que tiene cargados a su nombre, para ello ingresa a la opción de ver vehiculos y se le mostrarán en una tabla ordenada.
![Ventana](./img/image16.png)

### Visualización de servicios

Si el usuario ya ha generado servicios, la aplicación posee la capacidad de mostrar los servicios, para ello se utiliza una tabla con los datos solicitados. Es posible visualizarlo de 3 maneras diferentes: INORDEN, POSTORDEN Y PREORDEN.
![Ventana](./img/image17.png)

### Visualización de facturas

Si el usuario ya ha generado servicios, se le ha asociado una factura con ello, es por esto que la aplicación posee la capacidad de mostrar las facturas que se deben pagar, para ello se utiliza una tabla con los datos solicitados.
![Ventana](./img/image18.png)
