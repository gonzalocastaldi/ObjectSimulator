import { GetParameterResponse } from "../parameter_responses/get.parameter.response";
import { GetVariableResponse } from "../variable_responses/get.variable.response";


export interface GetMethodResponse {
  id: string;
  name: string;
  returnType: string;
  isAbstract: boolean;
  isSealed: boolean;
  isStatic: boolean;
  isVirtual: boolean;
  isOverride: boolean;
  accessModifier: string;
  parameters?: GetParameterResponse[];
  localVariables?: GetVariableResponse[];
  invokedMethods?: (string | null)[];
  [key: string]: unknown;
}
