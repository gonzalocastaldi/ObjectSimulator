import { GetAttributeResponse } from "../attribute_responses/get.attribute.response";
import { GetMethodResponse } from "../method_responses/get.method.response";

export interface GetClassResponse {
  id: string;
  name: string;
  isAbstract: boolean;
  isSealed: boolean;
  parentClass?: GetClassResponse | null;
  attributes?: GetAttributeResponse[];
  methods?: GetMethodResponse[];
  namespace: string;
  interfaces?: string[];
  [key: string]: unknown;
}
