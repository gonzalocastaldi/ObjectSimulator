import { CreateInterfaceMethodRequest } from "../method_requests/create.interface.method.request";

export interface CreateInterfaceRequest {
  name: string;
  interfaceMethods?: CreateInterfaceMethodRequest[];
  namespace: string;
}
