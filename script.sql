CREATE DATABASE monitoreo_pc;
USE monitoreo_pc;

CREATE TABLE laboratorios(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    ubicacion VARCHAR(100) NOT NULL
);

CREATE TABLE laboratorios(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    ubicacion VARCHAR(100) NOT NULL
);

CREATE TABLE computadoras(
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    sistema_operativo VARCHAR(100) NOT NULL,

    laboratorio_id INT,
    modelo_id INT,

    FOREIGN KEY (laboratorio_id)
        REFERENCES laboratorios(id),

    FOREIGN KEY (modelo_id)
        REFERENCES modelos_pc(id)
);

CREATE TABLE mediciones(
    id INT AUTO_INCREMENT PRIMARY KEY,

    computadora_id INT,

    cpu INT NOT NULL,
    ram DOUBLE NOT NULL,
    temperatura DOUBLE NOT NULL,
    conectada BOOLEAN,
    fecha DATETIME,

    FOREIGN KEY (computadora_id)
        REFERENCES computadoras(id)
);
