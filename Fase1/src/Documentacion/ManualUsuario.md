# Manual de Usuario

Al iniciar la aplicación se motrará la ventana del login:
![Ventana](./img/image.png)

Acá tendrá que ingresar sus credenciales para poder ingresar a la aplicación. Una vez ingresadas y validar que son correctas, se mostrará un menu en el cual se ingresará a la ventana que desee.
![Ventana](./img/image1.png)

La aplicación dispone de las siguientes funcionalidades:

## Cargas masivas

La funcionalidad de este apartado es la de ingresar los archivos con extensión .JSON los cules alimentarán a la aplicación. Acá se dispone de 3 posibles entradas, las cuales equivalen a 3 diferentes tipos de datos. Dependiendo el tipo de dato que se desee ingresar se almacenará en su estructura de datos correspondiente.
![Ventana](./img/image2.png)

## Ingreso individual

Si por el contrario, se dese ingresar un usuario, vehiculo, repuesto o servicio manualmente, la aplicacón tambien posee esta opción. Para ello se hace click en el botón de ingreso individual y se redirigirá a un menu donde se selecciona el tipo de emtrada que se deseea.
![Ventana](./img/image3.png).

### Ingresar usuarios

Si se deseea ingresar un usuario, se ingresa a la ventana correspondiente y se despliegan las opciones para poder ingresar la información del usuario, una vez finalizado de llenar la información correspondiente, se hace click en guardar y se almacenará el usuario en la estructura correspondiente. Es posible ver los usuarios si se hace click en el botón de ver usuarios.
![Ventana](./img/image4.png).

### Ingresar vehiculos

Si se deseea ingresar un vehiculo, se ingresa a la ventana correspondiente y se despliegan las opciones para poder ingresar la información del vehiculo, una vez finalizado de llenar la información correspondiente, se hace click en guardar y se almacenará el vehiculo en la estructura correspondiente. Es posible ver los vehiculos si se hace click en el botón de ver vehiculos.

![Ventana](./img/image5.png).

### Ingresar repuestos

Si se deseea ingresar un repuesto, se ingresa a la ventana correspondiente y se despliegan las opciones para poder ingresar la información del repuesto, una vez finalizado de llenar la información correspondiente, se hace click en guardar y se almacenará el repuesto en la estructura correspondiente. Es posible ver los repuestos si se hace click en el botón de ver repuestos.

![Ventana](./img/image6.png).

### Ingresar servicios

Si se deseea ingresar un servicio, se ingresa a la ventana correspondiente y se despliegan las opciones para poder ingresar la información del servicio, una vez finalizado de llenar la información correspondiente, se hace click en guardar y se almacenará el repuesto en la estructura correspondiente. Es imporrtante conocer que si el Id del repuesto o el Id del vehiculo no exite mostrará error y no se almacenará el servicio. Es posible ver los servicios si se hace click en el botón de ver servicios.
Además se generará una factura asociada al servicio, la cual se detalla más adelante.

![Ventana](./img/image7.png).

## Gestión de usuarios

![Ventana](./img/image8.png).
El sistema permite gestionar los usuarios existentes, para ello se ingresa a la ventana establecida y se mostrarán campos vacios, el único que se puede llenar es el del Id, pues en base a este se puede realizar alguna de las siguientes acciones:

### Mostrar

Al ingresar un Id y hacer click en el botón de mostrar, se verifica que el Id pertenezca a un usuario. En caso de si existir dicho usuario se mostrará toda su información y se hablitarán los campos para poder ser editados. Si no existe el Id se mostrará un error y se podrá corregir el Id.
![Ventana](./img/image9.png).

### Editar

Una vez elegido un Id valido, se mostrarán las información del usuario asociado al Id. Es posible editar los campos y una vez hechas las correcciones se puede hacer click en editar para guardar dichos cambios. Si no ocurre ningun error se guardarán los cambios y se mostrará la nueva información.
![Ventana](./img/image10.png).

### Eliminar

La aplicación tambien provee la funcionalidad de eliminar un usuario. De la misma manera en que se ha trabajado, se basa en el Id el cual se ingresa y al hacer click en eliminar, eliminará al usuario.
![Ventana](./img/image11.png).

## Generar servicio

Si se deseea ingresar un servicio, se ingresa a la ventana correspondiente y se despliegan las opciones para poder ingresar la información del servicio, una vez finalizado de llenar la información correspondiente, se hace click en guardar y se almacenará el repuesto en la estructura correspondiente. Es imporrtante conocer que si el Id del repuesto o el Id del vehiculo no exite mostrará error y no se almacenará el servicio. Es posible ver los servicios si se hace click en el botón de ver servicios.
Además se generará una factura asociada al servicio, la cual se detalla más adelante.

![Ventana](./img/image7.png).

## Cancelar factura

Como se mencionó antes, una vez creado un servicio se le asignará una factura, al momento de ingresar a este apartado se muestra la información de la última factura emitida. Es posible pagarla, haciendo click en el botón de Pagar.
El botón de ver facturas muestra la información de todas las facturas disponibles.
![Ventana](./img/image12.png).

## Reportes

Al terminar de hacer todas las funciones necesarias en nuestra aplicación se nos provee un apartado en donde podremos visualizar graficamente la información de las funcionalidades realizadas. Acá se nos despliega un menú en donde seleccionaremos el botón del reporte que se quiera visualizar.
![Ventana](./img/image13.png).

Por ejemplo si se desea visualizar el top 5 de vehiculos más antiguos se mostraría la siguiente ventana:
![Ventana](./img/image14.png).
