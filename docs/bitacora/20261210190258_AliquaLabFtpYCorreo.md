# AliquaLab: FTP y correo (subtarea 18)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar `FtpWebRequest` y `SmtpClient`.

## Cambios

- `IFileTransfer` (FluentFTP 55.1.0) e `IMailSender` (MailKit 5.1.0), ambos MIT.
- El almacén protegido ahora guarda credenciales por nombre.

## Decisiones

- FTP usa TLS si el servidor lo ofrece y avisa si cae a texto plano (`RequireTls` lo impide).
- SMTP nunca envía la clave sin TLS. Los certificados inválidos se rechazan.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 562 de 562 correctas, con servidores falsos locales.
- `dotnet list package --vulnerable --include-transitive`: sin vulnerabilidades.

## Pendientes y limitaciones

- Falta una interfaz o importador que cargue los datos FTP y de correo.
- El legacy tiene credenciales FTP en el código (`Menu23_Atencion.cs`, `Menu00_Base.cs`,
  `Menu52_ParametrizacionLocal.cs`); rotarlas.
