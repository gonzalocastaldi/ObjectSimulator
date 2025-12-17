import { GetInterfaceMethodResponse } from "../method_responses/get.interface.method.response";

export interface GetInterfaceResponse {
  id: string;
  name: string;
  interfaceMethods?: GetInterfaceMethodResponse[];
  interfaceNamespace: string;
  [key: string]: unknown;
}
