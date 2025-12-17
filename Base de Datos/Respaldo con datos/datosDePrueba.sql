INSERT INTO master.dbo.ApiKeys (Id) VALUES(N'3F2504E0-4F89-11D3-9A0C-0305E82C3301');

INSERT INTO master.dbo.Namespaces (Id, Name, ParentId) VALUES(N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D', N'Domain', NULL);

INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'3340927F-736D-41E5-BA83-0409E465431D', N'Notificacion', 1, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'FEEFA104-8E2F-4A41-8B0D-0EEA36B8B78F', N'Email', 0, 0, N'3340927F-736D-41E5-BA83-0409E465431D', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'8B787018-2721-40BC-9F6E-147ED2F0EEBE', N'SMS', 0, 0, N'3340927F-736D-41E5-BA83-0409E465431D', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'71A04006-5821-42A7-98C0-24AECCA4F7D2', N'AreaCalculatorVisitor', 0, 0, N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'018ED0C6-C7C7-450F-914A-2C412C954B8D', N'Dot', 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'Object', 0, 0, NULL, N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'7149088E-87AE-468E-A965-3EFD05B6DBFC', N'Auto', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'E58B0D15-7536-4D5B-BD9C-3F59614FC355', N'Notificador', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'32C846C3-35F6-4800-BAC3-52ECBF46F421', N'void', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07', N'Circle', 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'Shape', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'950D2652-8271-46B9-B8C6-7D0D499276B0', N'Motor', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E', N'int', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'AE6E7D28-F735-4DE3-8537-A936EEF32D3B', N'string', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'RecetaBebida', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'53E158D7-5B39-40EF-A63B-C2A878A3FB54', N'double', 0, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'FCBA4860-D58B-4637-918E-D047EBEF42BC', N'RecetaCafe', 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'Visitor', 1, 0, N'362AEB7B-DF5C-4662-B1A5-392C22C93518', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', N'Rectangle', 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');
INSERT INTO master.dbo.Classes
(Id, Name, IsAbstract, IsSealed, ParentClassId, ClassNamespaceId)
VALUES(N'48717A82-BCF0-4BF8-84E8-FFEBD08CF81A', N'RecetaTe', 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'191D82E4-81BF-411E-AEE6-EB0FEECBB92D');

INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'B52B8FCE-8C67-4384-9405-0990A6DE2C57', N'width', N'53E158D7-5B39-40EF-A63B-C2A878A3FB54', 1, N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', 0, N'53E158D7-5B39-40EF-A63B-C2A878A3FB54');
INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'C344B65F-F09A-4154-B7BB-51F15E2410EB', N'radius', N'53E158D7-5B39-40EF-A63B-C2A878A3FB54', 1, N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07', 0, N'53E158D7-5B39-40EF-A63B-C2A878A3FB54');
INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'2E787C75-E359-4EBD-B999-A0B5B7E3C90E', N'motorAuto', N'950D2652-8271-46B9-B8C6-7D0D499276B0', 1, N'7149088E-87AE-468E-A965-3EFD05B6DBFC', 0, N'950D2652-8271-46B9-B8C6-7D0D499276B0');
INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'02AA0097-9623-4850-AFE6-D5023A853D60', N'height', N'53E158D7-5B39-40EF-A63B-C2A878A3FB54', 1, N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', 0, N'53E158D7-5B39-40EF-A63B-C2A878A3FB54');
INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'21E13356-2844-422A-9F46-F1BB900BEFC8', N'y', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E', 1, N'018ED0C6-C7C7-450F-914A-2C412C954B8D', 0, N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E');
INSERT INTO master.dbo.[Attributes]
(Id, Name, TypeId, AccessModifier, ClassId, IsStatic, InstanceId)
VALUES(N'39362D5F-F6AE-4879-B794-F87779BDAA11', N'x', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E', 1, N'018ED0C6-C7C7-450F-914A-2C412C954B8D', 0, N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E');

INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'C7066996-C95D-4128-AB1C-19812256D3C9', N'draw', N'void', 1, 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'D2C0A143-0E5F-4C2C-9952-2169CB11DF62', N'FinalizarViaje', N'void', 0, 0, 0, N'7149088E-87AE-468E-A965-3EFD05B6DBFC', N'motorAuto.Apagar()', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'3368C966-0001-4BD5-8102-2569FA719082', N'move', N'void', 1, 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'31B028F0-A40D-44EB-9767-29CF51864376', N'Preparar', N'Object', 0, 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'this.HervirAgua();this.AgregarIngredientePrincipal();this.ServirEnTaza();this.AgregarExtras()', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'2DC76560-9285-47FB-9A4F-2FEEB304D11D', N'AgregarExtras', N'Object', 0, 0, 0, N'48717A82-BCF0-4BF8-84E8-FFEBD08CF81A', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'AB50A740-8B15-479A-AE44-56FED99C54B0', N'Enviar', N'void', 1, 0, 0, N'3340927F-736D-41E5-BA83-0409E465431D', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'96403975-5DFB-4605-BAD1-648468F13CA9', N'visitDot', N'double', 1, 0, 0, N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'C91C195E-FA4E-4C48-A1E9-6D68C007AB4F', N'ServirEnTaza', N'Object', 0, 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'627B720A-9145-448B-83C1-740293D22B96', N'AgregarIngredientePrincipal', N'Object', 0, 0, 0, N'FCBA4860-D58B-4637-918E-D047EBEF42BC', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'4CCA601D-6D77-4FA0-8015-747D11E3B4C4', N'visitCircle', N'double', 1, 0, 0, N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'FC630C7A-8E0C-4901-AB84-78609857FBD5', N'Enviar', N'void', 0, 0, 0, N'FEEFA104-8E2F-4A41-8B0D-0EEA36B8B78F', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'184FEFD1-6F0F-4456-8745-7E122C1E5077', N'visitCircle', N'double', 0, 0, 0, N'71A04006-5821-42A7-98C0-24AECCA4F7D2', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'F4573EB2-D28C-4EA1-A97F-8A1924BB0DB4', N'AgregarExtras', N'Object', 1, 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'6CEC7E17-F938-4938-B89F-8F01605F69B6', N'Notificar', N'void', 0, 0, 0, N'E58B0D15-7536-4D5B-BD9C-3F59614FC355', N'aviso.Enviar();aviso.Confirmar();otroAviso.Enviar();otroAviso.Confirmar()', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'BC879C84-2473-4098-B4FB-A49F3038AB76', N'Enviar', N'void', 0, 0, 0, N'8B787018-2721-40BC-9F6E-147ED2F0EEBE', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'CFDF69F4-9447-44DD-A822-B08317EFF165', N'Apagar', N'void', 0, 0, 0, N'950D2652-8271-46B9-B8C6-7D0D499276B0', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'DE0EDFE2-5651-43FD-8515-B15719C2B31F', N'accept', N'double', 1, 0, 0, N'11ECF1A3-7B83-4224-AE22-6552B7737E29', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'1759D4F2-0E30-4D19-83F2-B2D199E85F96', N'visitRectangle', N'double', 0, 0, 0, N'71A04006-5821-42A7-98C0-24AECCA4F7D2', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'AA345B8A-6237-4BF3-A32C-B77ABD4717AA', N'ToString', N'Object', 0, 0, 0, N'AE6E7D28-F735-4DE3-8537-A936EEF32D3B', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'0876623F-8EB8-463F-AA62-B80CA1F150D1', N'AgregarExtras', N'Object', 0, 0, 0, N'FCBA4860-D58B-4637-918E-D047EBEF42BC', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'44595B16-EC25-4006-A5AB-BFCB1A5B3E67', N'IniciarViaje', N'void', 0, 0, 0, N'7149088E-87AE-468E-A965-3EFD05B6DBFC', N'motorAuto.Encender();this.IniciarViaje()', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'4ECADAE1-47C2-4924-B280-CAA5837256B2', N'VisitRectangle', N'double', 1, 0, 0, N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'2E7E58E7-1862-4E4B-B39F-D11954CACF4E', N'Encender', N'void', 0, 0, 0, N'950D2652-8271-46B9-B8C6-7D0D499276B0', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'1634D0EB-A733-4DD2-85EE-D1E4783BD46E', N'HervirAgua', N'Object', 0, 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'B8EE6B3B-09EF-4B21-AEB6-D7A179E984D6', N'accept', N'double', 0, 0, 0, N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'D31BCCCE-AC53-462C-BF8D-DA7016DF8326', N'accept', N'double', 0, 0, 0, N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07', N'v.visitCircle(Circle)', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'D9EACDF0-BB7D-4068-A111-DF1E42E03DA4', N'AgregarIngredientePrincipal', N'Object', 1, 0, 0, N'100D17C1-9C87-4FAE-9F1F-BEB2A2EF6B70', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'E6097170-22F7-4ABD-B641-E67F29586AEB', N'Confirmar', N'void', 0, 0, 0, N'3340927F-736D-41E5-BA83-0409E465431D', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'73C4A07B-17D6-48F5-9184-EED2EB0F4888', N'visitDot', N'double', 0, 0, 0, N'71A04006-5821-42A7-98C0-24AECCA4F7D2', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'CE9BC15C-C6A3-4871-80C9-F033ED3723E3', N'AgregarIngredientePrincipal', N'Object', 0, 0, 0, N'48717A82-BCF0-4BF8-84E8-FFEBD08CF81A', N'', 0, 0, 0, NULL);
INSERT INTO master.dbo.Methods
(Id, Name, ReturnType, IsAbstract, IsSealed, AccessModifier, ClassId, InvokedMethodsString, IsOverride, IsStatic, IsVirtual, InterfaceId)
VALUES(N'BE14F240-705F-4E94-93F7-F9F52EB71756', N'accept', N'double', 0, 0, 0, N'018ED0C6-C7C7-450F-914A-2C412C954B8D', N'v.visitDot(Dot)', 0, 0, 0, NULL);

INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'CFDF69F4-9447-44DD-A822-B08317EFF165', N'D2C0A143-0E5F-4C2C-9952-2169CB11DF62');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'C91C195E-FA4E-4C48-A1E9-6D68C007AB4F', N'31B028F0-A40D-44EB-9767-29CF51864376');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'F4573EB2-D28C-4EA1-A97F-8A1924BB0DB4', N'31B028F0-A40D-44EB-9767-29CF51864376');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'1634D0EB-A733-4DD2-85EE-D1E4783BD46E', N'31B028F0-A40D-44EB-9767-29CF51864376');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'D9EACDF0-BB7D-4068-A111-DF1E42E03DA4', N'31B028F0-A40D-44EB-9767-29CF51864376');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'AB50A740-8B15-479A-AE44-56FED99C54B0', N'6CEC7E17-F938-4938-B89F-8F01605F69B6');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'FC630C7A-8E0C-4901-AB84-78609857FBD5', N'6CEC7E17-F938-4938-B89F-8F01605F69B6');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'E6097170-22F7-4ABD-B641-E67F29586AEB', N'6CEC7E17-F938-4938-B89F-8F01605F69B6');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'44595B16-EC25-4006-A5AB-BFCB1A5B3E67', N'44595B16-EC25-4006-A5AB-BFCB1A5B3E67');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'2E7E58E7-1862-4E4B-B39F-D11954CACF4E', N'44595B16-EC25-4006-A5AB-BFCB1A5B3E67');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'4CCA601D-6D77-4FA0-8015-747D11E3B4C4', N'D31BCCCE-AC53-462C-BF8D-DA7016DF8326');
INSERT INTO master.dbo.MethodInvocation
(InvokedMethodId, InvokerMethodId)
VALUES(N'96403975-5DFB-4605-BAD1-648468F13CA9', N'BE14F240-705F-4E94-93F7-F9F52EB71756');

INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'DDC7CF0B-D6DE-48E8-8C77-06CD59A77904', N'y', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E', N'3368C966-0001-4BD5-8102-2569FA719082', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'A9F7C7CD-ABEC-4F03-ABE7-0AF60EC9913E', N'x', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E', N'3368C966-0001-4BD5-8102-2569FA719082', N'B633AEBB-2BFE-4674-95B0-98DEE8DC6F7E');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'E00F9A24-8BED-46E7-9B47-1C875723D5A1', N'v', N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'DE0EDFE2-5651-43FD-8515-B15719C2B31F', N'76FD34D4-D087-4CBA-9426-D7843CF72802');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'73776B30-1EF5-46FD-93C6-548EF43E61A2', N'r', N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', N'4ECADAE1-47C2-4924-B280-CAA5837256B2', N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'7B43B886-FA4E-496A-B644-5542D50AFE8F', N'v', N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'BE14F240-705F-4E94-93F7-F9F52EB71756', N'76FD34D4-D087-4CBA-9426-D7843CF72802');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'091E26CE-3ED4-4984-922B-7030ED59045F', N'd', N'018ED0C6-C7C7-450F-914A-2C412C954B8D', N'96403975-5DFB-4605-BAD1-648468F13CA9', N'018ED0C6-C7C7-450F-914A-2C412C954B8D');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'CD6DD876-3F0B-4B3E-93E1-731A1EA9BBE5', N'v', N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'B8EE6B3B-09EF-4B21-AEB6-D7A179E984D6', N'76FD34D4-D087-4CBA-9426-D7843CF72802');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'E0AF158B-3BCD-454E-9EC3-78F148AA38F0', N'r', N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC', N'1759D4F2-0E30-4D19-83F2-B2D199E85F96', N'0091CAD0-B15F-43E6-B633-EA7D03FCC1AC');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'0EC95470-7521-4054-9203-981510608112', N'd', N'018ED0C6-C7C7-450F-914A-2C412C954B8D', N'73C4A07B-17D6-48F5-9184-EED2EB0F4888', N'018ED0C6-C7C7-450F-914A-2C412C954B8D');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'B805942F-8D48-4F14-8A1F-A7C64D419848', N'c', N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07', N'4CCA601D-6D77-4FA0-8015-747D11E3B4C4', N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'16AAA6C1-1FDD-4BBE-89E1-B77FB0512A95', N'c', N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07', N'184FEFD1-6F0F-4456-8745-7E122C1E5077', N'ADB3800F-EC59-49FE-8DAC-60519C9A5C07');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'BFC6134A-C38B-47BA-A18E-EEFEA6346EF9', N'aviso', N'3340927F-736D-41E5-BA83-0409E465431D', N'6CEC7E17-F938-4938-B89F-8F01605F69B6', N'3340927F-736D-41E5-BA83-0409E465431D');
INSERT INTO master.dbo.Parameters
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'ADF35156-D581-4639-8D5C-F4B8B9ABBCE1', N'v', N'76FD34D4-D087-4CBA-9426-D7843CF72802', N'D31BCCCE-AC53-462C-BF8D-DA7016DF8326', N'76FD34D4-D087-4CBA-9426-D7843CF72802');

INSERT INTO master.dbo.Variables
(Id, Name, TypeId, MethodId, InstanceId)
VALUES(N'E375D913-981C-4AE6-8DC6-DAE9EA00F532', N'otroAviso', N'FEEFA104-8E2F-4A41-8B0D-0EEA36B8B78F', N'6CEC7E17-F938-4938-B89F-8F01605F69B6', N'FEEFA104-8E2F-4A41-8B0D-0EEA36B8B78F');