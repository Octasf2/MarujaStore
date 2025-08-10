USE [master]
GO
/****** Object:  Database [Guayaquil]    Script Date: 13/8/2024 15:39:52 ******/
CREATE DATABASE [Guayaquil]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'Guayaquil', FILENAME = N'C:\data\Guayaquil.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'Guayaquil_log', FILENAME = N'C:\log\Guayaquil_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
GO
ALTER DATABASE [Guayaquil] SET COMPATIBILITY_LEVEL = 130
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [Guayaquil].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [Guayaquil] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [Guayaquil] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [Guayaquil] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [Guayaquil] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [Guayaquil] SET ARITHABORT OFF 
GO
ALTER DATABASE [Guayaquil] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [Guayaquil] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [Guayaquil] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [Guayaquil] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [Guayaquil] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [Guayaquil] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [Guayaquil] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [Guayaquil] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [Guayaquil] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [Guayaquil] SET  ENABLE_BROKER 
GO
ALTER DATABASE [Guayaquil] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [Guayaquil] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [Guayaquil] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [Guayaquil] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [Guayaquil] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [Guayaquil] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [Guayaquil] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [Guayaquil] SET RECOVERY FULL 
GO
ALTER DATABASE [Guayaquil] SET  MULTI_USER 
GO
ALTER DATABASE [Guayaquil] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [Guayaquil] SET DB_CHAINING OFF 
GO
ALTER DATABASE [Guayaquil] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [Guayaquil] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [Guayaquil] SET DELAYED_DURABILITY = DISABLED 
GO
EXEC sys.sp_db_vardecimal_storage_format N'Guayaquil', N'ON'
GO
ALTER DATABASE [Guayaquil] SET QUERY_STORE = OFF
GO
USE [Guayaquil]
GO
ALTER DATABASE SCOPED CONFIGURATION SET LEGACY_CARDINALITY_ESTIMATION = OFF;
GO
ALTER DATABASE SCOPED CONFIGURATION SET MAXDOP = 0;
GO
ALTER DATABASE SCOPED CONFIGURATION SET PARAMETER_SNIFFING = ON;
GO
ALTER DATABASE SCOPED CONFIGURATION SET QUERY_OPTIMIZER_HOTFIXES = OFF;
GO
USE [Guayaquil]
GO
/****** Object:  Table [dbo].[EmpleadoGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmpleadoGuayaquil](
	[id_empleado] [int] NOT NULL,
	[nombre_empleado] [varchar](50) NULL,
	[apellido_empleado] [varchar](50) NULL,
	[id_sucursal] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_empleado] ASC,
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[Empleados]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create view [dbo].[Empleados] 
as
select *from [WIN-00IKRCK31OG].Guayaquil.dbo.EmpleadoGuayaquil
union all
select *from [WIN-KD7AOPH8UUT].Quito.dbo.EmpleadoQuito
GO
/****** Object:  Table [dbo].[Telefono_empleadoGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Telefono_empleadoGuayaquil](
	[id_empleado] [int] NOT NULL,
	[telefono] [varchar](20) NOT NULL,
	[id_sucursal] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_empleado] ASC,
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[TelefonoEmpleados]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create view [dbo].[TelefonoEmpleados] 
as
select *from [WIN-00IKRCK31OG].Guayaquil.dbo.Telefono_empleadoGuayaquil
union all
select *from [WIN-KD7AOPH8UUT].Quito.dbo.Telefono_empleadoQuito
GO
/****** Object:  Table [dbo].[FacturaGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FacturaGuayaquil](
	[id_factura] [int] NOT NULL,
	[num_factura] [varchar](20) NULL,
	[fecha] [date] NULL,
	[monto] [decimal](10, 2) NULL,
	[id_sucursal] [int] NOT NULL,
	[id_empleado] [int] NULL,
	[id_cliente] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[id_factura] ASC,
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[Facturas]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create view [dbo].[Facturas]
as
select *from [WIN-00IKRCK31OG].Guayaquil.dbo.FacturaGuayaquil
union all
select *from [WIN-KD7AOPH8UUT].Quito.dbo.FacturaQuito
GO
/****** Object:  Table [dbo].[ClienteGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ClienteGuayaquil](
	[id_cliente] [int] NOT NULL,
	[nombre_cliente] [varchar](50) NULL,
	[apellido_cliente] [varchar](50) NULL,
	[telefono_cliente] [varchar](20) NULL,
	[direccion_cliente] [text] NULL,
	[id_sucursal] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_cliente] ASC,
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[Clientes]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create view [dbo].[Clientes]
as
select *from [WIN-00IKRCK31OG].Guayaquil.dbo.ClienteGuayaquil
union all
select *from [WIN-KD7AOPH8UUT].Quito.dbo.ClienteQuito
GO
/****** Object:  Table [dbo].[DetalleGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetalleGuayaquil](
	[id_factura] [int] NOT NULL,
	[id_producto] [int] NULL,
	[id_sucursal] [int] NOT NULL,
	[precio_detalle] [decimal](10, 2) NULL,
	[unidades] [int] NULL,
	[linea] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_factura] ASC,
	[id_sucursal] ASC,
	[linea] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InventarioGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InventarioGuayaquil](
	[id_producto] [int] NOT NULL,
	[stock_guayaquil] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[id_producto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Productos]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Productos](
	[id_producto] [int] NOT NULL,
	[nombre_producto] [varchar](100) NULL,
	[precio] [decimal](10, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[id_producto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sucursal]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sucursal](
	[id_sucursal] [int] NOT NULL,
	[ciudad] [varchar](50) NULL,
	[direccion_sucursal] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[id_sucursal] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ClienteGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[Sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[DetalleGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_producto])
REFERENCES [dbo].[Productos] ([id_producto])
GO
ALTER TABLE [dbo].[DetalleGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_factura], [id_sucursal])
REFERENCES [dbo].[FacturaGuayaquil] ([id_factura], [id_sucursal])
GO
ALTER TABLE [dbo].[EmpleadoGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[Sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[FacturaGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_sucursal])
REFERENCES [dbo].[Sucursal] ([id_sucursal])
GO
ALTER TABLE [dbo].[FacturaGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_empleado], [id_sucursal])
REFERENCES [dbo].[EmpleadoGuayaquil] ([id_empleado], [id_sucursal])
GO
ALTER TABLE [dbo].[FacturaGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_cliente], [id_sucursal])
REFERENCES [dbo].[ClienteGuayaquil] ([id_cliente], [id_sucursal])
GO
ALTER TABLE [dbo].[InventarioGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_producto])
REFERENCES [dbo].[Productos] ([id_producto])
GO
ALTER TABLE [dbo].[Telefono_empleadoGuayaquil]  WITH CHECK ADD FOREIGN KEY([id_empleado], [id_sucursal])
REFERENCES [dbo].[EmpleadoGuayaquil] ([id_empleado], [id_sucursal])
GO
ALTER TABLE [dbo].[ClienteGuayaquil]  WITH CHECK ADD  CONSTRAINT [ck_id_sucursal_4] CHECK  (([id_sucursal]='2'))
GO
ALTER TABLE [dbo].[ClienteGuayaquil] CHECK CONSTRAINT [ck_id_sucursal_4]
GO
ALTER TABLE [dbo].[EmpleadoGuayaquil]  WITH CHECK ADD  CONSTRAINT [ck_id_sucursal] CHECK  (([id_sucursal]='2'))
GO
ALTER TABLE [dbo].[EmpleadoGuayaquil] CHECK CONSTRAINT [ck_id_sucursal]
GO
ALTER TABLE [dbo].[FacturaGuayaquil]  WITH CHECK ADD  CONSTRAINT [ck_id_sucursal_3] CHECK  (([id_sucursal]='2'))
GO
ALTER TABLE [dbo].[FacturaGuayaquil] CHECK CONSTRAINT [ck_id_sucursal_3]
GO
ALTER TABLE [dbo].[Telefono_empleadoGuayaquil]  WITH CHECK ADD  CONSTRAINT [ck_id_sucursal_2] CHECK  (([id_sucursal]='2'))
GO
ALTER TABLE [dbo].[Telefono_empleadoGuayaquil] CHECK CONSTRAINT [ck_id_sucursal_2]
GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarCliente]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ActualizarCliente]
    @IdCliente NVARCHAR(50),
    @PrimerNombre NVARCHAR(50),
    @PrimerApellido NVARCHAR(50),
    @Telefono NVARCHAR(13),
    @Direccion NVARCHAR(255),
    @IdSucursal INT
AS
BEGIN
    UPDATE ClienteGuayaquil
    SET nombre_cliente = @PrimerNombre,
        apellido_cliente = @PrimerApellido,
        telefono_cliente = @Telefono,
        direccion_cliente = @Direccion,
        id_sucursal = @IdSucursal
    WHERE id_cliente = @IdCliente;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_ActualizarStock]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ActualizarStock]
    @CodigoBarra NVARCHAR(50),
    @Cantidad INT
AS
BEGIN
    -- Verifica si el producto existe en la tabla InventarioGuayaquil
    IF EXISTS (SELECT 1 FROM InventarioGuayaquil WHERE id_producto = @CodigoBarra)
    BEGIN
        -- Si el producto existe, actualiza el stock sumando la cantidad comprada
        UPDATE InventarioGuayaquil
        SET stock_guayaquil = stock_guayaquil + @Cantidad
        WHERE id_producto = @CodigoBarra;
    END
    ELSE
    BEGIN
        -- Si el producto no existe, inserta una nueva fila con el stock inicial
        INSERT INTO InventarioGuayaquil (id_producto, stock_guayaquil)
        VALUES (@CodigoBarra, @Cantidad);
    END
END
GO
/****** Object:  StoredProcedure [dbo].[sp_BuscarEmpleadoGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BuscarEmpleadoGuayaquil]
    @Buscar NVARCHAR(50)
AS
BEGIN
    SELECT 
        e.id_empleado, 
        e.nombre_empleado, 
        e.apellido_empleado, 
        e.id_sucursal, 
        t.telefono
    FROM EmpleadoGuayaquil e
    LEFT JOIN Telefono_empleadoGuayaquil t ON e.id_empleado = t.id_empleado
    WHERE 
        e.id_empleado LIKE '%' + @Buscar + '%' OR
        e.nombre_empleado LIKE '%' + @Buscar + '%' OR
        e.apellido_empleado LIKE '%' + @Buscar + '%' OR
        e.id_sucursal LIKE '%' + @Buscar + '%' OR
        t.telefono LIKE '%' + @Buscar + '%';
END
GO
/****** Object:  StoredProcedure [dbo].[sp_BuscarNombre_cliente]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BuscarNombre_cliente]
    @Buscar NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM ClienteGuayaquil
    WHERE nombre_cliente LIKE '%' + @Buscar + '%'
       OR apellido_cliente LIKE '%' + @Buscar + '%'
       OR telefono_cliente LIKE '%' + @Buscar + '%'
       OR direccion_cliente LIKE '%' + @Buscar + '%';
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_BuscarProductos]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_BuscarProductos]
    @Nombre NVARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        p.id_producto,
        p.nombre_producto,
        p.precio,
        COALESCE(i.stock_guayaquil, 0) AS stock_guayaquil
    FROM 
        Productos p
    LEFT JOIN 
        InventarioGuayaquil i
    ON 
        p.id_producto = i.id_producto
    WHERE 
        (@Nombre IS NULL OR p.nombre_producto LIKE '%' + @Nombre + '%')
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarCliente]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_EliminarCliente]
    @IdCliente NVARCHAR(50)
AS
BEGIN
    DELETE FROM ClienteGuayaquil
    WHERE id_cliente = @IdCliente;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarEmpleado]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_EliminarEmpleado]
    @ID_EMPLEADO INT,
    @ID_SUCURSAL INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Eliminar registros en la tabla Telefono_empleadoGuayaquil
        DELETE FROM Telefono_empleadoGuayaquil
        WHERE id_empleado = @ID_EMPLEADO AND id_sucursal = @ID_SUCURSAL;

        -- Eliminar registros en la tabla EmpleadoGuayaquil
        DELETE FROM EmpleadoGuayaquil
        WHERE id_empleado = @ID_EMPLEADO AND id_sucursal = @ID_SUCURSAL;

        -- Si no se eliminó ningún registro, lanzar un error
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('No existe el Empleado', 16, 1);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        -- Reenviar el error
        THROW;
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_EliminarEmpleadoGuayaquil]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_EliminarEmpleadoGuayaquil]
    @ID_EMPLEADO INT,
    @ID_SUCURSAL INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Imprimir los valores recibidos para depuración
    PRINT 'ID_EMPLEADO recibido: ' + CAST(@ID_EMPLEADO AS NVARCHAR(10));
    PRINT 'ID_SUCURSAL recibido: ' + CAST(@ID_SUCURSAL AS NVARCHAR(10));
    
    -- Verificar si el empleado existe
    IF NOT EXISTS (
        SELECT 1 
        FROM EmpleadoGuayaquil 
        WHERE id_empleado = @ID_EMPLEADO 
          AND id_sucursal = @ID_SUCURSAL
    )
    BEGIN
        RAISERROR('No existe el Empleado con los parámetros proporcionados.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- Eliminar registros en la tabla Telefono_empleadoGuayaquil
        DELETE FROM Telefono_empleadoGuayaquil
        WHERE id_empleado = @ID_EMPLEADO 
          AND id_sucursal = @ID_SUCURSAL;

        -- Eliminar registros en la tabla EmpleadoGuayaquil
        DELETE FROM EmpleadoGuayaquil
        WHERE id_empleado = @ID_EMPLEADO 
          AND id_sucursal = @ID_SUCURSAL;

        COMMIT TRANSACTION;
        PRINT 'Empleado eliminado con éxito';
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        -- Captura y muestra el error
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarCliente]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertarCliente]
    @IdCliente INT,  -- Añadir parámetro para id_cliente
    @PrimerNombre NVARCHAR(50),
    @PrimerApellido NVARCHAR(50),
    @Telefono NVARCHAR(13),
    @Direccion NVARCHAR(255),
    @IdSucursal INT
AS
BEGIN
    INSERT INTO ClienteGuayaquil (id_cliente, nombre_cliente, apellido_cliente, telefono_cliente, direccion_cliente, id_sucursal)
    VALUES (@IdCliente, @PrimerNombre, @PrimerApellido, @Telefono, @Direccion, @IdSucursal);
END
GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarEmpleado]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertarEmpleado]
    @ID_EMPLEADO INT,
    @NOMBRE_EMPLEADO VARCHAR(50),
    @APELLIDO_EMPLEADO VARCHAR(50),
    @ID_SUCURSAL INT,
    @TELEFONO VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Insertar en la tabla EmpleadoGuayaquil
        INSERT INTO EmpleadoGuayaquil (id_empleado, nombre_empleado, apellido_empleado, id_sucursal)
        VALUES (@ID_EMPLEADO, @NOMBRE_EMPLEADO, @APELLIDO_EMPLEADO, @ID_SUCURSAL);

        -- Insertar en la tabla Telefono_empleadoGuayaquil
        INSERT INTO Telefono_empleadoGuayaquil (id_empleado, telefono, id_sucursal)
        VALUES (@ID_EMPLEADO, @TELEFONO, @ID_SUCURSAL);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        -- Enviar mensaje de error
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END


GO
/****** Object:  StoredProcedure [dbo].[sp_InsertarProductoConInventario]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_InsertarProductoConInventario]
    @CodigoBarra NVARCHAR(50),
    @NombreProducto NVARCHAR(255),
    @Precio DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    -- Iniciar una transacción
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Insertar el nuevo producto en la tabla Productos
        INSERT INTO Productos (id_producto, nombre_producto, precio)
        VALUES (@CodigoBarra, @NombreProducto, @Precio);

        -- Insertar el producto en InventarioGuayaquil con stock inicial 0
        INSERT INTO InventarioGuayaquil (id_producto, stock_guayaquil)
        VALUES (@CodigoBarra, 0);

        -- Confirmar la transacción
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Deshacer la transacción en caso de error
        ROLLBACK TRANSACTION;

        -- Propagar el error
        THROW;
    END CATCH
END;
GO
/****** Object:  StoredProcedure [dbo].[sp_ModificarEmpleado]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ModificarEmpleado]
    @ID_EMPLEADO INT,
    @NOMBRE_EMPLEADO VARCHAR(50),
    @APELLIDO_EMPLEADO VARCHAR(50),
    @ID_SUCURSAL INT,
    @TELEFONO VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Actualizar en la tabla EmpleadoGuayaquil
        UPDATE EmpleadoGuayaquil
        SET nombre_empleado = @NOMBRE_EMPLEADO,
            apellido_empleado = @APELLIDO_EMPLEADO,
            id_sucursal = @ID_SUCURSAL
        WHERE id_empleado = @ID_EMPLEADO;

        -- Actualizar en la tabla Telefono_empleadoGuayaquil
        IF EXISTS (SELECT 1 FROM Telefono_empleadoGuayaquil WHERE id_empleado = @ID_EMPLEADO AND id_sucursal = @ID_SUCURSAL)
        BEGIN
            UPDATE Telefono_empleadoGuayaquil
            SET telefono = @TELEFONO
            WHERE id_empleado = @ID_EMPLEADO AND id_sucursal = @ID_SUCURSAL;
        END
        ELSE
        BEGIN
            INSERT INTO Telefono_empleadoGuayaquil (id_empleado, telefono, id_sucursal)
            VALUES (@ID_EMPLEADO, @TELEFONO, @ID_SUCURSAL);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        -- Enviar mensaje de error
        DECLARE @ErrorMessage NVARCHAR(4000);
        DECLARE @ErrorSeverity INT;
        DECLARE @ErrorState INT;

        SELECT
            @ErrorMessage = ERROR_MESSAGE(),
            @ErrorSeverity = ERROR_SEVERITY(),
            @ErrorState = ERROR_STATE();

        RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
/****** Object:  StoredProcedure [dbo].[sp_ModificarProducto]    Script Date: 13/8/2024 15:39:52 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ModificarProducto]
    @CodigoBarra NVARCHAR(50),
    @NombreProducto NVARCHAR(100),
    @PrecioPaquete DECIMAL(18, 2)
AS
BEGIN
    -- Verifica si el producto con el CódigoBarra existe
    IF EXISTS (SELECT 1 FROM Productos WHERE id_producto = @CodigoBarra)
    BEGIN
        -- Actualiza el nombre y el precio del producto
        UPDATE Productos
        SET nombre_producto = @NombreProducto,
            precio = @PrecioPaquete
        WHERE id_producto = @CodigoBarra;

        PRINT 'Producto modificado con éxito.';
    END
    ELSE
    BEGIN
        -- El producto no existe
        PRINT '¡ERROR! El producto no existe.';
    END
END;
GO
USE [master]
GO
ALTER DATABASE [Guayaquil] SET  READ_WRITE 
GO
