import { CreateNamespaceResponse } from "./create.namespace.response";
import { GetClassResponse } from "../class_responses/get.class.response";
import { CreateInterfaceResponse } from "../interface_responses/create.interface.response";

export interface GetNamespaceResponse {
  id: string;
  name: string;
  parent: string | null;
  children?: CreateNamespaceResponse[];
  classes?: GetClassResponse[];
  interfaces?: CreateInterfaceResponse[];
  [key: string]: unknown;
}
