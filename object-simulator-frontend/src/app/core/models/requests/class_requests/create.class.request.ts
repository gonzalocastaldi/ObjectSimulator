import { CreateAttributeRequest } from "../attribute_requests/create.attribute.request";
import { CreateMethodRequest } from "../method_requests/create.method.request";

export interface CreateClassRequest {
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  parentClass?: string | null;
  attributes?: CreateAttributeRequest[];
  methods?: CreateMethodRequest[];
  namespace: string;
  interfaces?: string[];
}
