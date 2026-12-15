CREATE ROLE skipmaster_student LOGIN PASSWORD 'skipmaster_dev';
CREATE ROLE skipmaster_professor LOGIN PASSWORD 'skipmaster_dev';
CREATE ROLE skipmaster_history LOGIN PASSWORD 'skipmaster_dev';
CREATE ROLE skipmaster_queue LOGIN PASSWORD 'skipmaster_dev';

CREATE DATABASE skipmaster_student OWNER skipmaster_student;
CREATE DATABASE skipmaster_professor OWNER skipmaster_professor;
CREATE DATABASE skipmaster_history OWNER skipmaster_history;

REVOKE CONNECT ON DATABASE skipmaster_student, skipmaster_professor, skipmaster_history FROM PUBLIC;
GRANT CONNECT ON DATABASE skipmaster_professor TO skipmaster_queue;
