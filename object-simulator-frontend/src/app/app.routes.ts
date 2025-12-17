import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { SectionsComponent } from './pages/sections/sections.component';
import { ClassPageComponent } from './pages/specific_object/class_page/class-page.component';
import { MethodPageComponent } from './pages/specific_object/method_page/method-page.component';
import { AttributePageComponent } from './pages/specific_object/attribute_page/attribute-page.component';
import { VariablePageComponent } from './pages/specific_object/variable_page/variable-page.component';
import { ParameterPageComponent } from './pages/specific_object/parameter_page/parameter-page.component';
import { NamespacePageComponent } from './pages/specific_object/namespace_page/namespace-page.component';
import { InterfacePageComponent } from './pages/specific_object/interface_page/interface-page.component';
import { SimulationPageComponent } from './pages/simulation/simulation-page.component';

export const routes: Routes = [
    // agregar las rutas de los componentes/paginas
    { path: '', component: HomeComponent },
    { path: 'secciones', component: SectionsComponent },
    { path: 'clase', component: ClassPageComponent },
    { path: 'metodo', component: MethodPageComponent },
    { path: 'atributo', component: AttributePageComponent },
    { path: 'variable', component: VariablePageComponent },
    { path: 'parametro', component: ParameterPageComponent },
    { path: 'namespace', component: NamespacePageComponent },
    { path: 'interfaz', component: InterfacePageComponent },
    { path: 'simulador', component: SimulationPageComponent }
];
