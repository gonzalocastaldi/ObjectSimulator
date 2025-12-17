import { CreateParameterRequest } from "../parameter_requests/create.parameter.request";
import { CreateVariableRequest } from "../variable_requests/create.variable.request";

export interface CreateMethodRequest {
  name: string;
  returnType: string;
  isAbstract: boolean;
  isSealed: boolean;
  isStatic: boolean;
  isVirtual: boolean;
  isOverride: boolean;
  accessModifier: string;
  parameters?: CreateParameterRequest[];
  localVariables?: CreateVariableRequest[];
  invokedMethods?: string[];
}
