export interface GetAttributeResponse {
  id: string;
  name: string;
  type: string;
  instance: string;
  accessModifier: string;
  [key: string]: unknown;
}
