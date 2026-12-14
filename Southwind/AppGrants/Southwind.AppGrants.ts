//////////////////////////////////
//Auto-generated. Do NOT modify!//
//////////////////////////////////

import { MessageKey, QueryKey, Type, EnumType, registerSymbol } from '../../Framework/Signum/React/Reflection'
import * as Entities from '../../Framework/Signum/React/Signum.Entities'
import * as Authorization from '../../Framework/Extensions/Signum.Authorization/Signum.Authorization'
import * as Customers from '../Customers/Southwind.Customers'


export namespace SouthwindAppGrantsMessage {
  export const TheAppNeverGetsMoreRightsThanTheUserWithARoleItGetsNoMoreThanThisRoleEither: MessageKey = new MessageKey("SouthwindAppGrantsMessage", "TheAppNeverGetsMoreRightsThanTheUserWithARoleItGetsNoMoreThanThisRoleEither");
  export const WithARoleLikeCustomerAppTheAppOnlySeesTheOrdersOfThisCustomer: MessageKey = new MessageKey("SouthwindAppGrantsMessage", "WithARoleLikeCustomerAppTheAppOnlySeesTheOrdersOfThisCustomer");
}

export const SouthwindGrantMixin: Type<SouthwindGrantMixin> = new Type<SouthwindGrantMixin>("SouthwindGrantMixin");
export interface SouthwindGrantMixin extends Entities.MixinEntity {
  Type: "SouthwindGrantMixin";
  role: Entities.Lite<Authorization.RoleEntity> | null;
  customer: Entities.Lite<Customers.CustomerEntity> | null;
}

