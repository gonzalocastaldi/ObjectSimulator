import { GetParameterResponse } from "../parameter_responses/get.parameter.response";

export interface GetInterfaceMethodResponse {
  name: string;
  returnType: string;
  parameters?: GetParameterResponse[];
}
