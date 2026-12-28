CREATE TABLE routes (
    number         integer PRIMARY KEY,
    departure_port varchar(100) NOT NULL,
    arrival_port   varchar(100) NOT NULL,
    price          numeric(10,2) NOT NULL CHECK (price > 0),
    duration       integer NOT NULL CHECK (duration > 0)
);

CREATE TABLE commanders (
    id      varchar(10) PRIMARY KEY,
    fio     varchar(150) NOT NULL,
    address varchar(200) NOT NULL,
    phone   varchar(30)  NOT NULL,
    hours   integer NOT NULL CHECK (hours >= 0)
);

CREATE TABLE planes (
    number       varchar(10) PRIMARY KEY,
    model        varchar(50) NOT NULL,
    made_date    date NOT NULL CHECK (made_date <= CURRENT_DATE),
    service_life integer NOT NULL CHECK (service_life >= 0),
    ready        boolean NOT NULL DEFAULT true,
    commander_id varchar(10) NOT NULL UNIQUE REFERENCES commanders(id) ON DELETE RESTRICT
);

CREATE TABLE flights (
    number        varchar(10) PRIMARY KEY,
    route_number  integer NOT NULL REFERENCES routes(number) ON DELETE RESTRICT,
    plane_number  varchar(10) NOT NULL REFERENCES planes(number) ON DELETE RESTRICT,
    departure     timestamp NOT NULL,
    cancelled     boolean NOT NULL DEFAULT false,
    cancel_reason varchar(200)
);

CREATE TABLE passengers (
    passport varchar(20) PRIMARY KEY,
    fio      varchar(150) NOT NULL,
    address  varchar(200) NOT NULL,
    phone    varchar(30)  NOT NULL
);

CREATE TABLE tickets (
    flight_number varchar(10) NOT NULL REFERENCES flights(number) ON DELETE RESTRICT,
    passport      varchar(20) NOT NULL REFERENCES passengers(passport) ON DELETE RESTRICT,
    PRIMARY KEY (flight_number, passport)
);

CREATE TABLE users (
    login         varchar(50) PRIMARY KEY,
    password_hash varchar(200) NOT NULL
);

CREATE INDEX flights_route_idx ON flights(route_number);
CREATE INDEX flights_plane_idx ON flights(plane_number);
CREATE INDEX flights_departure_idx ON flights(departure);
CREATE INDEX tickets_passport_idx ON tickets(passport);

INSERT INTO routes VALUES
 (101,'Шереметьево','Пулково',5000,90),
 (102,'Храброво','Шереметьево',6500,150),
 (103,'Внуково','Сочи',7800,160),
 (104,'Пулково','Казань',5400,120),
 (105,'Домодедово','Толмачёво',11000,240);

INSERT INTO commanders VALUES
 ('K001','Иванов Иван Иванович','Москва','8-495-123-45-67',3500),
 ('K002','Смирнов Алексей Петрович','Санкт-Петербург','8-812-222-33-44',5200),
 ('K003','Кузнецов Олег Игоревич','Калининград','8-4012-55-66-77',2800),
 ('K004','Попов Дмитрий Сергеевич','Казань','8-843-111-22-33',4100),
 ('K005','Соколов Андрей Викторович','Сочи','8-862-444-55-66',6000);

INSERT INTO planes VALUES
 ('RA-12345','Боинг-737','2018-05-10',15,true,'K001'),
 ('RA-64001','Ту-134','1998-03-12',30,true,'K002'),
 ('RA-86002','Ил-62','1995-07-01',35,false,'K003'),
 ('RA-74003','Боинг-747','2012-11-20',25,true,'K004'),
 ('RA-89004','Суперджет-100','2020-02-15',20,true,'K005');

INSERT INTO flights VALUES
 ('SU101',101,'RA-12345', date_trunc('hour', LOCALTIMESTAMP) - interval '40 days', false, NULL),
 ('SU102',102,'RA-64001', date_trunc('hour', LOCALTIMESTAMP) - interval '25 days', false, NULL),
 ('SU103',103,'RA-74003', date_trunc('hour', LOCALTIMESTAMP) - interval '10 days', true, 'Погодные условия'),
 ('SU104',104,'RA-89004', date_trunc('hour', LOCALTIMESTAMP) - interval '3 days', false, NULL),
 ('SU105',105,'RA-86002', date_trunc('hour', LOCALTIMESTAMP) + interval '5 days', true, 'Неисправность самолёта'),
 ('SU106',101,'RA-12345', date_trunc('hour', LOCALTIMESTAMP) + interval '20 days', false, NULL),
 ('SU107',102,'RA-74003', date_trunc('hour', LOCALTIMESTAMP) + interval '35 days', false, NULL),
 ('SU108',103,'RA-89004', date_trunc('hour', LOCALTIMESTAMP) + interval '50 days', false, NULL);

INSERT INTO passengers VALUES
 ('4501 123456','Петров Пётр Петрович','СПб','8-812-456-78-90'),
 ('4502 234567','Сидорова Анна Олеговна','Москва','8-916-111-22-33'),
 ('2703 345678','Волков Игорь Денисович','Калининград','8-911-222-33-44'),
 ('9204 456789','Морозова Елена Павловна','Казань','8-917-333-44-55'),
 ('0305 567890','Фёдоров Максим Юрьевич','Сочи','8-918-444-55-66'),
 ('4506 678901','Николаева Ольга Ивановна','Тверь','8-920-555-66-77');

INSERT INTO tickets VALUES
 ('SU101','4501 123456'), ('SU101','4502 234567'), ('SU102','2703 345678'),
 ('SU104','9204 456789'), ('SU104','0305 567890'), ('SU106','4506 678901'),
 ('SU106','4501 123456'), ('SU107','2703 345678');
