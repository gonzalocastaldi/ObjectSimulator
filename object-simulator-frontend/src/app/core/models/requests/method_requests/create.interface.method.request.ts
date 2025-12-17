import { CreateParameterRequest } from "../parameter_requests/create.parameter.request";

export interface CreateInterfaceMethodRequest {
  name: string;
  returnType: string;
  parameters?: CreateParameterRequest[];
}
